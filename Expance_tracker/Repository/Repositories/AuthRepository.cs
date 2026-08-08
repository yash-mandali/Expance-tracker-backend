using Dapper;
using Expance_tracker.DTOs;
using Expance_tracker.Models;
using Expance_tracker.Repository.IRepositories;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Expance_tracker.Repository.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly string _connectionstring;

        public AuthRepository(IConfiguration config)
        {
            _connectionstring = config.GetConnectionString("dbconnection");
        }

        public async Task<int> RegisterUserAsync(Register user)
        {
            try 
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@FullName", user.FullName);
                parameters.Add("@Email", user.Email);
                parameters.Add("@PasswordHash", BCrypt.Net.BCrypt.HashPassword(user.PasswordHash));
                parameters.Add("@newId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await connection.ExecuteAsync("sp_registeruser", parameters, commandType: CommandType.StoredProcedure);
                return parameters.Get<int>("@newId");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<User> LoginUser(LoginDTO login)
        {
            try 
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@Email", login.Email);
                var user = await connection.QueryFirstOrDefaultAsync<User>(
                  "sp_LoginUser",
                  parameters,
                  commandType: CommandType.StoredProcedure
                );

                if (user == null)
                    return null;

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(login.PasswordHash, user.PasswordHash);

                if (!isPasswordValid)
                    return null;

                return user;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<UsersDTO> getUserProfile(int userid)
        {
            try
            {
                using var connection = new SqlConnection(_connectionstring);
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userid);
                var updatedrows = await connection.QueryFirstOrDefaultAsync<UsersDTO>("sp_getUserData", parameters, commandType: CommandType.StoredProcedure);
                return updatedrows;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
