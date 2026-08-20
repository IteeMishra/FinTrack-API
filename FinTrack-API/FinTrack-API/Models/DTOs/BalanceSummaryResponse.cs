namespace FinTrack_API.Models.DTOs
{
    /// <summary>
    /// Summary of all balances for a user.
    /// </summary>
    public class BalanceSummaryResponse
    {
        public int UserId { get; set; }

        /// <summary>
        /// Users who owe money to this user.
        /// </summary>
        public List<UserBalance> OwedToMe { get; set; } = new List<UserBalance>();

        /// <summary>
        /// Users to whom this user owes money.
        /// </summary>
        public List<UserBalance> IOwe { get; set; } = new List<UserBalance>();

        /// <summary>
        /// Total amount owed to this user.
        /// </summary>
        public decimal TotalOwedToMe { get; set; }

        /// <summary>
        /// Total amount this user owes to others.
        /// </summary>
        public decimal TotalIOwe { get; set; }

        /// <summary>
        /// Net balance (positive means user is owed money,
        /// negative means user owes money).
        /// </summary>
        public decimal NetBalance { get; set; }
    }
}