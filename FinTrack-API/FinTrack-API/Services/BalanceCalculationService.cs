using FinTrack_API.Interfaces;
using FinTrack_API.Models;
using FinTrack_API.Models.DTOs;
using FinTrack_API.Models.Enums;

namespace FinTrack_API.Services
{
    /// <summary>
    /// Service for calculating expense splits and user balances.
    /// </summary>
    public class BalanceCalculationService : IBalanceCalculationService
    {
        private readonly ISharedExpenseRepository _sharedExpenseRepository;

        public BalanceCalculationService(
            ISharedExpenseRepository sharedExpenseRepository)
        {
            _sharedExpenseRepository = sharedExpenseRepository
                ?? throw new ArgumentNullException(nameof(sharedExpenseRepository));
        }

        /// <summary>
        /// Creates a shared expense and calculates each participant's share.
        /// </summary>
        public async Task<SharedExpense> CreateSharedExpenseAsync(
            CreateSharedExpenseRequest request)
        {
            ValidateSharedExpenseRequest(request);

            var sharedExpense = new SharedExpense
            {
                CreatorId = request.CreatorId,
                Description = request.Description,
                TotalAmount = request.TotalAmount,
                SplitType = request.SplitType,
                CreatedAt = DateTime.UtcNow
            };

            var participants = CalculateParticipantShares(request);

            sharedExpense.Participants = participants;

            return await _sharedExpenseRepository.CreateAsync(sharedExpense);
        }

        /// <summary>
        /// Gets the balance summary for a specific user.
        /// </summary>
        public async Task<BalanceSummaryResponse> GetUserBalancesAsync(
            int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.",
                    nameof(userId));
            }

            var userParticipations =
                await _sharedExpenseRepository
                    .GetParticipantsByUserIdAsync(userId);

            var balances =
                CalculateNetBalances(userId, userParticipations);

            return balances;
        }

        // Private helper methods
        private void ValidateSharedExpenseRequest(
            CreateSharedExpenseRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (request.CreatorId <= 0)
            {
                throw new ArgumentException(
                    "Invalid creator ID.",
                    nameof(request.CreatorId));
            }

            if (request.TotalAmount <= 0)
            {
                throw new ArgumentException(
                    "Total amount must be greater than zero.",
                    nameof(request.TotalAmount));
            }

            if (request.Participants == null ||
                request.Participants.Count < 2)
            {
                throw new ArgumentException(
                    "At least 2 participants are required.",
                    nameof(request.Participants));
            }
        }

        private List<ExpenseParticipant> CalculateParticipantShares(
            CreateSharedExpenseRequest request)
        {
            var participants = new List<ExpenseParticipant>();

            if (request.SplitType == SplitType.Equal)
            {
                var equalShare =
                    request.TotalAmount / request.Participants.Count;

                foreach (var participant in request.Participants)
                {
                    participants.Add(new ExpenseParticipant
                    {
                        UserId = participant.UserId,
                        ShareAmount = equalShare,
                        IsPaid = false
                    });
                }
            }
            else if (request.SplitType == SplitType.Custom)
            {
                var totalCustomAmount =
                    request.Participants.Sum(p => p.CustomAmount ?? 0);

                if (totalCustomAmount != request.TotalAmount)
                {
                    throw new ArgumentException(
                        "Custom participant amounts must equal the total expense amount.");
                }

                foreach (var participant in request.Participants)
                {
                    participants.Add(new ExpenseParticipant
                    {
                        UserId = participant.UserId,
                        ShareAmount = participant.CustomAmount ?? 0,
                        IsPaid = false
                    });
                }
            }

            return participants;
        }

        private BalanceSummaryResponse CalculateNetBalances(
            int userId,
            IEnumerable<ExpenseParticipant> userParticipations)
        {
            var result = new BalanceSummaryResponse
            {
                UserId = userId
            };

            foreach (var participation in userParticipations)
            {
                var expense = participation.SharedExpense;

                if (expense == null)
                {
                    continue;
                }

                if (expense.CreatorId == userId)
                {
                    continue;
                }

                var balance = new UserBalance
                {
                    UserId = userId,
                    OtherUserId = expense.CreatorId,
                    Amount = participation.ShareAmount
                };

                result.IOwe.Add(balance);
                result.TotalIOwe += participation.ShareAmount;
            }

            result.NetBalance =
                result.TotalOwedToMe - result.TotalIOwe;

            return result;
        }
    }
}