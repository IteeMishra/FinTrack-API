using FinTrack_API.Interfaces;
using FinTrack_API.Models;

namespace FinTrack_API.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository
                ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<Transaction> CreateTransactionAsync(
            Transaction transaction)
        {
            if (transaction == null)
            {
                throw new ArgumentNullException(nameof(transaction));
            }

            if (transaction.Amount <= 0)
            {
                throw new ArgumentException(
                    "Amount must be greater than zero.",
                    nameof(transaction.Amount));
            }

            if (string.IsNullOrWhiteSpace(transaction.Description))
            {
                throw new ArgumentException(
                    "Description is required.",
                    nameof(transaction.Description));
            }

            transaction.CreatedAt = DateTime.UtcNow;

            return await _repository.CreateAsync(transaction);
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByUserAsync(
            int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.",
                    nameof(userId));
            }

            return await _repository.GetByUserIdAsync(userId);
        }

        public async Task<int> DeleteAllTransactionsAsync(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.",
                    nameof(userId));
            }

            return await _repository.DeleteAllByUserIdAsync(userId);
        }
    }
}