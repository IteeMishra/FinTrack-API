using FinTrack_API.Data;
using FinTrack_API.Interfaces;
using FinTrack_API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTrack_API.Repositories
{
    /// <summary>
    /// Repository for managing shared expense data access operations.
    /// </summary>
    public class SharedExpenseRepository : ISharedExpenseRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedExpenseRepository"/> class.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Thrown when context is null.
        /// </exception>
        /// <param name="context">The database context.</param>
        public SharedExpenseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Creates a new shared expense with participants.
        /// </summary>
        public async Task<SharedExpense> CreateAsync(SharedExpense sharedExpense)
        {
            _context.SharedExpenses.Add(sharedExpense);
            await _context.SaveChangesAsync();

            return sharedExpense;
        }

        /// <summary>
        /// Gets all expense participants for a specific user.
        /// </summary>
        public async Task<IEnumerable<ExpenseParticipant>> GetParticipantsByUserIdAsync(int userId)
        {
            return await _context.ExpenseParticipants
                .Include(p => p.SharedExpense)
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        /// <summary>
        /// Gets a shared expense by ID including participants.
        /// </summary>
        public async Task<SharedExpense?> GetByIdAsync(int expenseId)
        {
            return await _context.SharedExpenses
                .Include(e => e.Participants)
                .FirstOrDefaultAsync(e => e.Id == expenseId);
        }
    }
}