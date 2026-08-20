using FinTrack_API.Models;

namespace FinTrack_API.Interfaces
{
    public interface ITransactionRepository
    {
        Task<Transaction> CreateAsync(Transaction transaction);

        Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId);

        Task<int> DeleteAllByUserIdAsync(int userId);
    }
}