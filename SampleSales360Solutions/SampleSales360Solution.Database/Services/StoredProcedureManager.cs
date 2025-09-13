using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using SampleSales360Solution.Database.Models;
using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SampleSales360Solution.Database.Services
{
    /// <summary>
    /// Implementation of stored procedure management service
    /// </summary>
    public class StoredProcedureManager : IStoredProcedureManager
    {
        private readonly ILogger<StoredProcedureManager> _logger;

        public StoredProcedureManager(ILogger<StoredProcedureManager> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Deploy all stored procedures to the database
        /// </summary>
        public async Task<bool> DeployStoredProceduresAsync(string connectionString)
        {
            try
            {
                _logger.LogInformation("Starting stored procedure deployment...");

                var storedProcedures = await GetAvailableStoredProceduresAsync();
                int successCount = 0;
                int totalCount = storedProcedures.Count();

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                foreach (var sp in storedProcedures)
                {
                    try
                    {
                        _logger.LogInformation("Deploying stored procedure: {ProcedureName}", sp.Name);

                        // Check if procedure exists and get current version
                        var currentVersion = await GetStoredProcedureVersionAsync(connectionString, sp.Name);
                        
                        if (currentVersion != null)
                        {
                            _logger.LogInformation("Stored procedure {ProcedureName} exists with version {CurrentVersion}. Updating to version {NewVersion}", 
                                sp.Name, currentVersion, sp.Version);
                        }
                        else
                        {
                            _logger.LogInformation("Creating new stored procedure: {ProcedureName} version {Version}", sp.Name, sp.Version);
                        }

                        // Execute the SQL script in batches (split by GO statements)
                        await ExecuteSqlInBatchesAsync(connection, sp.SqlContent);

                        successCount++;
                        _logger.LogInformation("Successfully deployed stored procedure: {ProcedureName}", sp.Name);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error deploying stored procedure: {ProcedureName}", sp.Name);
                    }
                }

                _logger.LogInformation("Stored procedure deployment completed. {SuccessCount}/{TotalCount} procedures deployed successfully.", 
                    successCount, totalCount);

                return successCount == totalCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during stored procedure deployment");
                return false;
            }
        }

        /// <summary>
        /// Execute SQL script in batches separated by GO statements
        /// </summary>
        private async Task ExecuteSqlInBatchesAsync(SqlConnection connection, string sqlScript)
        {
            // Split the script by GO statements (case insensitive)
            var batches = SplitSqlScript(sqlScript);

            foreach (var batch in batches)
            {
                var trimmedBatch = batch.Trim();
                
                // Skip empty batches
                if (string.IsNullOrWhiteSpace(trimmedBatch))
                    continue;

                // Skip PRINT statements as they may cause issues in some contexts
                if (trimmedBatch.StartsWith("PRINT ", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogDebug("Skipping PRINT statement: {PrintStatement}", trimmedBatch);
                    continue;
                }

                try
                {
                    using var command = new SqlCommand(trimmedBatch, connection);
                    command.CommandTimeout = 300; // 5 minutes timeout
                    await command.ExecuteNonQueryAsync();
                    
                    _logger.LogDebug("Successfully executed SQL batch: {BatchPreview}", 
                        trimmedBatch.Length > 100 ? trimmedBatch.Substring(0, 100) + "..." : trimmedBatch);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error executing SQL batch: {Batch}", trimmedBatch);
                    throw; // Re-throw to fail the entire deployment for this procedure
                }
            }
        }

        /// <summary>
        /// Split SQL script into batches using GO statements
        /// </summary>
        private static List<string> SplitSqlScript(string sqlScript)
        {
            var batches = new List<string>();
            
            // Split by GO statements (with word boundaries to avoid matching within words)
            // This regex matches GO at the beginning of a line (with optional whitespace)
            var goBatches = Regex.Split(sqlScript, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (var batch in goBatches)
            {
                var trimmedBatch = batch.Trim();
                if (!string.IsNullOrWhiteSpace(trimmedBatch))
                {
                    batches.Add(trimmedBatch);
                }
            }

            return batches;
        }

        /// <summary>
        /// Check if a stored procedure exists in the database
        /// </summary>
        public async Task<bool> StoredProcedureExistsAsync(string connectionString, string procedureName)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                const string sql = @"
                    SELECT COUNT(*)
                    FROM sys.procedures 
                    WHERE name = @ProcedureName AND type = 'P'";

                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ProcedureName", procedureName);

                var count = (int)await command.ExecuteScalarAsync();
                return count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if stored procedure exists: {ProcedureName}", procedureName);
                return false;
            }
        }

        /// <summary>
        /// Get the version of a stored procedure from its comments
        /// </summary>
        public async Task<string?> GetStoredProcedureVersionAsync(string connectionString, string procedureName)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                const string sql = @"
                    SELECT OBJECT_DEFINITION(object_id) AS Definition
                    FROM sys.procedures 
                    WHERE name = @ProcedureName AND type = 'P'";

                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ProcedureName", procedureName);

                var definition = await command.ExecuteScalarAsync() as string;
                
                if (string.IsNullOrEmpty(definition))
                    return null;

                // Extract version from comments using regex
                var versionMatch = Regex.Match(definition, @"--\s*Version:\s*(\d+\.\d+\.\d+)", RegexOptions.IgnoreCase);
                return versionMatch.Success ? versionMatch.Groups[1].Value : "Unknown";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stored procedure version: {ProcedureName}", procedureName);
                return null;
            }
        }

        /// <summary>
        /// Execute GetActiveAllProducts stored procedure
        /// </summary>
        public async Task<IEnumerable<ActiveProductResult>> GetActiveAllProductsAsync(string connectionString, GetActiveAllProductsParameters parameters)
        {
            try
            {
                _logger.LogInformation("Executing sp_GetActiveAllProducts with parameters: {@Parameters}", parameters);

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                using var command = new SqlCommand("sp_GetActiveAllProducts", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120; // 2 minutes timeout

                // Add parameters
                command.Parameters.AddWithValue("@BrandIds", (object?)parameters.BrandIds ?? DBNull.Value);
                command.Parameters.AddWithValue("@SubBrandIds", (object?)parameters.SubBrandIds ?? DBNull.Value);
                command.Parameters.AddWithValue("@Categories", (object?)parameters.Categories ?? DBNull.Value);
                command.Parameters.AddWithValue("@MinPrice", (object?)parameters.MinPrice ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaxPrice", (object?)parameters.MaxPrice ?? DBNull.Value);
                command.Parameters.AddWithValue("@SearchTerm", (object?)parameters.SearchTerm ?? DBNull.Value);
                command.Parameters.AddWithValue("@SortBy", parameters.SortBy ?? "ProductName");
                command.Parameters.AddWithValue("@SortDescending", parameters.SortDescending);
                command.Parameters.AddWithValue("@Page", (object?)parameters.Page ?? DBNull.Value);
                command.Parameters.AddWithValue("@PageSize", (object?)parameters.PageSize ?? DBNull.Value);

                var results = new List<ActiveProductResult>();

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var result = new ActiveProductResult
                    {
                        ProductId = reader.GetInt32("ProductId"),
                        ProductName = reader.GetString("ProductName"),
                        ProductDescription = reader.GetString("ProductDescription"),
                        Price = reader.GetDecimal("Price"),
                        Stock = reader.GetInt32("Stock"),
                        Category = reader.GetString("Category"),
                        ProductIsActive = reader.GetBoolean("ProductIsActive"),
                        ProductCreated = reader.GetDateTime("ProductCreated"),
                        ProductCreatedBy = reader.GetString("ProductCreatedBy"),

                        BrandId = reader.GetInt32("BrandId"),
                        BrandName = reader.GetString("BrandName"),
                        BrandDescription = reader.GetString("BrandDescription"),
                        BrandCountry = reader.GetString("BrandCountry"),
                        BrandWebsite = reader.GetString("BrandWebsite"),
                        BrandIsActive = reader.GetBoolean("BrandIsActive"),

                        SubBrandId = reader.IsDBNull("SubBrandId") ? null : reader.GetInt32("SubBrandId"),
                        SubBrandName = reader.IsDBNull("SubBrandName") ? null : reader.GetString("SubBrandName"),
                        SubBrandDescription = reader.IsDBNull("SubBrandDescription") ? null : reader.GetString("SubBrandDescription"),
                        SubBrandCategory = reader.IsDBNull("SubBrandCategory") ? null : reader.GetString("SubBrandCategory"),
                        SubBrandIsActive = reader.IsDBNull("SubBrandIsActive") ? null : reader.GetBoolean("SubBrandIsActive")
                    };

                    results.Add(result);
                }

                _logger.LogInformation("sp_GetActiveAllProducts executed successfully. Retrieved {Count} products.", results.Count);
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing sp_GetActiveAllProducts");
                throw;
            }
        }

        /// <summary>
        /// Get list of all available stored procedures from embedded resources
        /// </summary>
        public async Task<IEnumerable<StoredProcedureInfo>> GetAvailableStoredProceduresAsync()
        {
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceNames = assembly.GetManifestResourceNames()
                    .Where(name => name.EndsWith(".sql"))
                    .ToList();

                var storedProcedures = new List<StoredProcedureInfo>();

                foreach (var resourceName in resourceNames)
                {
                    using var stream = assembly.GetManifestResourceStream(resourceName);
                    if (stream == null) continue;

                    using var reader = new StreamReader(stream);
                    var content = await reader.ReadToEndAsync();

                    // Extract procedure name from file name
                    var fileName = resourceName.Split('.').Reverse().Skip(1).First();
                    
                    // Extract version from content
                    var versionMatch = Regex.Match(content, @"--\s*Version:\s*(\d+\.\d+\.\d+)", RegexOptions.IgnoreCase);
                    var version = versionMatch.Success ? versionMatch.Groups[1].Value : "1.0.0";

                    // Extract description
                    var descriptionMatch = Regex.Match(content, @"--\s*Description:\s*(.+)", RegexOptions.IgnoreCase);
                    var description = descriptionMatch.Success ? descriptionMatch.Groups[1].Value.Trim() : "No description available";

                    storedProcedures.Add(new StoredProcedureInfo
                    {
                        Name = fileName,
                        SqlContent = content,
                        Version = version,
                        Description = description,
                        CreatedDate = DateTime.UtcNow
                    });
                }

                _logger.LogInformation("Found {Count} stored procedures in embedded resources.", storedProcedures.Count);
                return storedProcedures;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading stored procedures from embedded resources");
                return Enumerable.Empty<StoredProcedureInfo>();
            }
        }
    }
}