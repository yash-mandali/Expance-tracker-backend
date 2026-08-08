using Expance_tracker.DTOs;
using Expance_tracker.Models;

namespace Expance_tracker.Repository.IRepositories
{
    public interface ITransactionRepository
    {
        Task<int> AddTransaction(AddTransactionRequest cat);
        Task<IEnumerable<getAllTransactionsDTO>> GetAllTransactions(int userid);
        Task<int> updateTransaction(UpdateTransactionDTO dto);
        Task<int> DeleteTransaction(int id);
        Task<getAllTransactionsDTO> GetTransactionByTransactionId(int id);
        Task<TransactionSummaryDTO> getTransactionSummary();
        Task<IEnumerable<ExportTransactionDTO>> ExportTransactions(ExportTransactionRequest request);
    }
}
