
using FinTrack_API.Models.DTOs;
using FinTrack_API.Models;

namespace FinTrack_API.Interfaces
{
    /// <summary>
    /// Defines the contract for balance calculation and expense splitting operations.
    /// </summary>
    public interface IBalanceCalculationService
    {
        /// <summary>
        /// Creates a shared expense and calculates each participant's share.
        /// </summary>
        /// <param name="request">The shared expense creation request.</param>
        /// <returns>The created shared expense.</returns>
        Task<SharedExpense> CreateSharedExpenseAsync(
            CreateSharedExpenseRequest request);

        /// <summary>
        /// Computes net balances for a user showing who they owe and who owes them.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>Balance summary for the user.</returns>
        Task<BalanceSummaryResponse> GetUserBalancesAsync(int userId);
    }
}