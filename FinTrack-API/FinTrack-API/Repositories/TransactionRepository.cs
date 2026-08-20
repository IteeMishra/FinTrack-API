using FinTrack_API.Data;
using FinTrack_API.Interfaces;
using FinTrack_API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTrack_API.Repositories
{
    /// <summary>
    /// Repository for managing transaction data access operations.
    /// </summary>
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when context is null.
        /// </exception>
        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Creates a new transaction.
        /// </summary>
        public async Task<Transaction> CreateAsync(Transaction transaction)
        {
            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            return transaction;
        }

        /// <summary>
        /// Retrieves all transactions for a specific user,
        /// ordered by transaction date descending.
        /// </summary>
        /// <param name="userId">
        /// The ID of the user whose transactions to retrieve.
        /// </param>
        /// <returns>
        /// A collection of transactions belonging to the specified user.
        /// </returns>
        public async Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        /// <summary>
        /// Deletes all transactions for a specific user.
        /// </summary>
        /// <param name="userId">
        /// The ID of the user whose transactions to delete.
        /// </param>
        /// <returns>
        /// The number of transactions deleted.
        /// </returns>
        public async Task<int> DeleteAllByUserIdAsync(int userId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.UserId == userId)
                .ToListAsync();

            _context.Transactions.RemoveRange(transactions);

            return await _context.SaveChangesAsync();
        }
    }
}