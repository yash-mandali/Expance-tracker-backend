using Dapper;
using Expance_tracker.DTOs;
using Expance_tracker.Models;
using Expance_tracker.Repository.IRepositories;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Expance_tracker.Repository.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly string _connectionstring;

        public CategoryRepository(IConfiguration config)
        {
            _connectionstring = config.GetConnectionString("dbconnection");
        }

        public async Task<int> AddCategory(AddCategory cat)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", cat.UserId);
                parameters.Add("@CategoryName", cat.CategoryName);
                parameters.Add("@Type", cat.Type);

                var categoryId = await connection.ExecuteScalarAsync<int>("sp_AddCategory", parameters, commandType: CommandType.StoredProcedure);
                return categoryId;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<CategoryDTO>> GetAllCategory(int userid)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userid);

                var data = await connection.QueryAsync<CategoryDTO>("sp_getAllCategory", parameters, commandType: CommandType.StoredProcedure);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<CategoryDTO>> GetExpenseCategory(int userid)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userid);

                var data = await connection.QueryAsync<CategoryDTO>("sp_getExpenseCategory", parameters, commandType: CommandType.StoredProcedure);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<CategoryDTO>> GetIncomeCategory(int userid)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userid);

                var data = await connection.QueryAsync<CategoryDTO>("sp_getIncomeCategory", parameters, commandType: CommandType.StoredProcedure);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> DeleteCategory(int categoryId, int userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@CategoryId", categoryId);
                parameters.Add("@UserId", userId);

                var updatedrows = await connection.ExecuteAsync("sp_DeleteCategory", parameters, commandType: CommandType.StoredProcedure);
                return updatedrows;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<GetCategoryWiseDataResponse>> GetCategoryWiseData(int UserId, string TransactionType)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId",UserId);
                parameters.Add("@TransactionType", TransactionType);
                var data = await connection.QueryAsync<GetCategoryWiseDataResponse>("sp_GetCategoryWiseData", parameters, commandType: CommandType.StoredProcedure);
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
