using SampleSales360Solution.Database.Models;

namespace SampleSales360Solution.Database.Services
{
    /// <summary>
    /// Interface for managing stored procedures deployment and execution
    /// </summary>
    public interface IStoredProcedureManager
    {
        /// <summary>
        /// Deploy all stored procedures to the database
        /// </summary>
        /// <param name="connectionString">Database connection string</param>
        /// <returns>Task representing the deployment operation</returns>
        Task<bool> DeployStoredProceduresAsync(string connectionString);

        /// <summary>
        /// Check if a stored procedure exists in the database
        /// </summary>
        /// <param name="connectionString">Database connection string</param>
        /// <param name="procedureName">Name of the stored procedure</param>
        /// <returns>True if procedure exists, false otherwise</returns>
        Task<bool> StoredProcedureExistsAsync(string connectionString, string procedureName);

        /// <summary>
        /// Get the version of a stored procedure
        /// </summary>
        /// <param name="connectionString">Database connection string</param>
        /// <param name="procedureName">Name of the stored procedure</param>
        /// <returns>Version string or null if not found</returns>
        Task<string?> GetStoredProcedureVersionAsync(string connectionString, string procedureName);

        /// <summary>
        /// Execute GetActiveAllProducts stored procedure
        /// </summary>
        /// <param name="connectionString">Database connection string</param>
        /// <param name="parameters">Stored procedure parameters</param>
        /// <returns>List of active products</returns>
        Task<IEnumerable<ActiveProductResult>> GetActiveAllProductsAsync(string connectionString, GetActiveAllProductsParameters parameters);

        /// <summary>
        /// Get list of all available stored procedures
        /// </summary>
        /// <returns>List of stored procedure information</returns>
        Task<IEnumerable<StoredProcedureInfo>> GetAvailableStoredProceduresAsync();
    }
}