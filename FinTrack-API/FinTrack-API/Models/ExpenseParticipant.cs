using System.ComponentModel.DataAnnotations;

namespace FinTrack_API.Models
{
    /// <summary>
    /// Represents a participant's share in a shared expense.
    /// </summary>
    public class ExpenseParticipant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SharedExpenseId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public decimal ShareAmount { get; set; }

        public bool IsPaid { get; set; } = false;

        /// <summary>
        /// Navigation property to the shared expense.
        /// </summary>
        public SharedExpense? SharedExpense { get; set; }
    }
}