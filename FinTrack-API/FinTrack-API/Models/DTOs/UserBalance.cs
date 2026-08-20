namespace FinTrack_API.Models.DTOs
{
    /// <summary>
    /// Represents the balance between two users.
    /// </summary>
    public class UserBalance
    {
        /// <summary>
        /// The user who owes money.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// The user to whom money is owed.
        /// </summary>
        public int OtherUserId { get; set; }

        /// <summary>
        /// The net amount owed (positive means UserId owes OtherUserId).
        /// </summary>
        public decimal Amount { get; set; }
    }
}