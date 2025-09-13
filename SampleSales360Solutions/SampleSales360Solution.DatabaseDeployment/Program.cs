using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SampleSales360Solution.Database.Services;
using SampleSales360Solution.Database.Models;

namespace SampleSales360Solution.DatabaseDeployment
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddCommandLine(args)
                .AddEnvironmentVariables()
                .Build();

            // Create host builder
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Register services
                    services.AddScoped<IStoredProcedureManager, StoredProcedureManager>();
                    services.AddSingleton<DatabaseDeploymentService>();
                })
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                    logging.AddConfiguration(configuration.GetSection("Logging"));
                })
                .Build();

            // Get services
            var logger = host.Services.GetRequiredService<ILogger<Program>>();
            var deploymentService = host.Services.GetRequiredService<DatabaseDeploymentService>();

            try
            {
                logger.LogInformation("=== SampleSales360Solution Database Deployment Tool ===");
                logger.LogInformation("Starting database deployment process...");

                // Parse command line arguments
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                var forceUpdate = args.Contains("--force") || configuration.GetValue<bool>("DatabaseDeployment:ForceUpdate");
                var autoDeploy = configuration.GetValue<bool>("DatabaseDeployment:AutoDeploy");

                if (string.IsNullOrEmpty(connectionString))
                {
                    logger.LogError("No connection string found. Please check your appsettings.json file.");
                    Environment.Exit(1);
                }

                logger.LogInformation("Connection String: {ConnectionString}", MaskConnectionString(connectionString));
                logger.LogInformation("Force Update: {ForceUpdate}", forceUpdate);
                logger.LogInformation("Auto Deploy: {AutoDeploy}", autoDeploy);

                // Run deployment
                var success = await deploymentService.RunDeploymentAsync(connectionString, forceUpdate, autoDeploy);

                if (success)
                {
                    logger.LogInformation("? Database deployment completed successfully!");
                    Environment.Exit(0);
                }
                else
                {
                    logger.LogError("? Database deployment failed!");
                    Environment.Exit(1);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "? Fatal error during database deployment");
                Environment.Exit(1);
            }
        }

        private static string MaskConnectionString(string connectionString)
        {
            // Mask sensitive information in connection string for logging
            return connectionString
                .Replace("Password=", "Password=***", StringComparison.OrdinalIgnoreCase)
                .Replace("pwd=", "pwd=***", StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// Service for handling database deployment operations
    /// </summary>
    public class DatabaseDeploymentService
    {
        private readonly IStoredProcedureManager _storedProcedureManager;
        private readonly ILogger<DatabaseDeploymentService> _logger;

        public DatabaseDeploymentService(
            IStoredProcedureManager storedProcedureManager,
            ILogger<DatabaseDeploymentService> logger)
        {
            _storedProcedureManager = storedProcedureManager;
            _logger = logger;
        }

        public async Task<bool> RunDeploymentAsync(string connectionString, bool forceUpdate, bool autoDeploy)
        {
            try
            {
                _logger.LogInformation("?? Checking available stored procedures...");
                
                // Get available stored procedures
                var availableStoredProcedures = await _storedProcedureManager.GetAvailableStoredProceduresAsync();
                
                _logger.LogInformation("Found {Count} stored procedures to deploy:", availableStoredProcedures.Count());
                
                foreach (var sp in availableStoredProcedures)
                {
                    _logger.LogInformation("  - {Name} (v{Version}): {Description}", sp.Name, sp.Version, sp.Description);
                }

                if (!autoDeploy && !forceUpdate)
                {
                    Console.WriteLine("\nDo you want to proceed with deployment? (y/N): ");
                    var response = Console.ReadLine();
                    if (!string.Equals(response, "y", StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogInformation("Deployment cancelled by user.");
                        return false;
                    }
                }

                _logger.LogInformation("?? Starting stored procedure deployment...");

                // Test database connection
                if (!await TestDatabaseConnectionAsync(connectionString))
                {
                    _logger.LogError("Failed to connect to database. Please check your connection string.");
                    return false;
                }

                // Deploy stored procedures
                var deploymentSuccess = await _storedProcedureManager.DeployStoredProceduresAsync(connectionString);

                if (deploymentSuccess)
                {
                    _logger.LogInformation("? All stored procedures deployed successfully!");
                    
                    // Verify deployment
                    await VerifyDeploymentAsync(connectionString, availableStoredProcedures);
                    
                    return true;
                }
                else
                {
                    _logger.LogError("? Some stored procedures failed to deploy. Check the logs for details.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during deployment process");
                return false;
            }
        }

        private async Task<bool> TestDatabaseConnectionAsync(string connectionString)
        {
            try
            {
                _logger.LogInformation("?? Testing database connection...");
                
                using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                await connection.OpenAsync();
                
                _logger.LogInformation("? Database connection successful!");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Database connection failed");
                return false;
            }
        }

        private async Task VerifyDeploymentAsync(string connectionString, IEnumerable<StoredProcedureInfo> expectedProcedures)
        {
            try
            {
                _logger.LogInformation("?? Verifying deployment...");
                
                int verifiedCount = 0;
                
                foreach (var sp in expectedProcedures)
                {
                    var exists = await _storedProcedureManager.StoredProcedureExistsAsync(connectionString, sp.Name);
                    if (exists)
                    {
                        var version = await _storedProcedureManager.GetStoredProcedureVersionAsync(connectionString, sp.Name);
                        _logger.LogInformation("? {ProcedureName} - Version: {Version}", sp.Name, version ?? "Unknown");
                        verifiedCount++;
                    }
                    else
                    {
                        _logger.LogWarning("? {ProcedureName} - Not found in database", sp.Name);
                    }
                }
                
                _logger.LogInformation("?? Verification complete: {VerifiedCount}/{TotalCount} procedures verified", 
                    verifiedCount, expectedProcedures.Count());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during deployment verification");
            }
        }
    }
}