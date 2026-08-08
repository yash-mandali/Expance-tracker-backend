using Dapper;
using Expance_tracker.DTOs;
using Expance_tracker.Models;
using Expance_tracker.Repository.IRepositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Expance_tracker.Repository.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly string _connectionstring;

        public TransactionRepository(IConfiguration config)
        {
            _connectionstring = config.GetConnectionString("dbconnection");
        }

        public async Task<int> AddTransaction(AddTransactionRequest cat)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", cat.UserId);
                parameters.Add("@CategoryId", cat.CategoryId);
                parameters.Add("@Amount", cat.Amount);
                parameters.Add("@Description", cat.Description);
                parameters.Add("@TransactionType", cat.TransactionType);
                parameters.Add("@TransactionDate", cat.TransactionDate);

                var TransactionId = await connection.ExecuteScalarAsync<int>("sp_AddTransaction", parameters, commandType: CommandType.StoredProcedure);
                return TransactionId;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<getAllTransactionsDTO>> GetAllTransactions(int userid)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userid);

                var data = await connection.QueryAsync<getAllTransactionsDTO>("sp_getAllTransactions", parameters, commandType: CommandType.StoredProcedure);
                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> updateTransaction(UpdateTransactionDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@TransactionId", dto.TransactionId);
                parameters.Add("@UserId", dto.UserId);
                parameters.Add("@CategoryId", dto.CategoryId);
                parameters.Add("@Amount", dto.Amount);
                parameters.Add("@Description", dto.Description);
                parameters.Add("@TransactionType", dto.TransactionType);
                parameters.Add("@TransactionDate", dto.TransactionDate);
                var result = await connection.ExecuteAsync("sp_UpdateTransaction", parameters, commandType:CommandType.StoredProcedure);
                return result;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> DeleteTransaction(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@TransactionId", id);

                var updatedrows = await connection.ExecuteAsync("sp_deleteTransaction", parameters, commandType: CommandType.StoredProcedure);
                return updatedrows;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<getAllTransactionsDTO> GetTransactionByTransactionId(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("TransactionId", id);

                var updatedrows = await connection.QueryFirstOrDefaultAsync<getAllTransactionsDTO>("sp_getTransactionByTId", parameters, commandType: CommandType.StoredProcedure);
                return updatedrows;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<TransactionSummaryDTO> getTransactionSummary()
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var data = await connection.QueryFirstOrDefaultAsync<TransactionSummaryDTO>("sp_GetTransactionSummary", commandType: CommandType.StoredProcedure);
                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<ExportTransactionDTO>> ExportTransactions(ExportTransactionRequest request)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);

                var parameters = new DynamicParameters();

                parameters.Add("@UserId", request.UserId);
                parameters.Add("@FromDate", request.FromDate);
                parameters.Add("@ToDate", request.ToDate);
                parameters.Add("@Month", request.Month);
                parameters.Add("@Year", request.Year);

                var data = await connection.QueryAsync<ExportTransactionDTO>(
                    "sp_ExportTransactions",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
