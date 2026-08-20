using FinTrack_API.Models;

namespace FinTrack_API.Interfaces
{
    public interface ITransactionService
    {
        Task<Transaction> CreateTransactionAsync(
            Transaction transaction);

        Task<IEnumerable<Transaction>> GetTransactionsByUserAsync(
            int userId);

        Task<int> DeleteAllTransactionsAsync(
            int userId);
    }
}