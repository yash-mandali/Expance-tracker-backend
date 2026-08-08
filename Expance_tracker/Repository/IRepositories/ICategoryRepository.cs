
using Expance_tracker.DTOs;

namespace Expance_tracker.Repository.IRepositories
{
    public interface ICategoryRepository
    {
        Task<int> AddCategory(AddCategory cat);
        Task<IEnumerable<CategoryDTO>> GetAllCategory(int userid);
        Task<IEnumerable<CategoryDTO>> GetExpenseCategory(int userid);
        Task<IEnumerable<CategoryDTO>> GetIncomeCategory(int userid);
        Task<int> DeleteCategory(int categoryId, int userId);
        Task<IEnumerable<GetCategoryWiseDataResponse>> GetCategoryWiseData(int UserId, string TransactionType);
    }
}
