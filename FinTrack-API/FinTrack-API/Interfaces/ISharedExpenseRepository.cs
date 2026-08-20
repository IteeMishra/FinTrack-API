using FinTrack_API.Models;

namespace FinTrack_API.Interfaces
{
    /// <summary>
    /// Defines the contract for shared expense data access operations.
    /// </summary>
    public interface ISharedExpenseRepository
    {
        /// <summary>
        /// Creates a new shared expense with participants.
        /// </summary>
        /// <param name="sharedExpense">
        /// The shared expense to create.
        /// </param>
        /// <returns>
        /// The created shared expense with generated ID.
        /// </returns>
        Task<SharedExpense> CreateAsync(SharedExpense sharedExpense);

        /// <summary>
        /// Gets all expense participants for a specific user.
        /// </summary>
        /// <param name="userId">
        /// The ID of the user.
        /// </param>
        /// <returns>
        /// A collection of expense participants.
        /// </returns>
        Task<IEnumerable<ExpenseParticipant>> GetParticipantsByUserIdAsync(
            int userId);

        /// <summary>
        /// Gets a shared expense by ID including participants.
        /// </summary>
        /// <param name="expenseId">
        /// The ID of the shared expense.
        /// </param>
        /// <returns>
        /// The shared expense with participants.
        /// </returns>
        Task<SharedExpense?> GetByIdAsync(int expenseId);
    }
}