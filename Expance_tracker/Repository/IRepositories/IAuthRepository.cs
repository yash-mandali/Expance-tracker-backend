using Expance_tracker.DTOs;
using Expance_tracker.Models;

namespace Expance_tracker.Repository.IRepositories
{
    public interface IAuthRepository
    {
        Task<int> RegisterUserAsync(Register user);
        Task<User> LoginUser(LoginDTO login);
        Task<UsersDTO> getUserProfile(int userid);
    }
}
