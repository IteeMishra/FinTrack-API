using System.ComponentModel.DataAnnotations;
using FinTrack_API.Models.Enums;

namespace FinTrack_API.Models
{
    /// <summary>
    /// Represents a shared expense that can be split among multiple participants.
    /// </summary>
    public class SharedExpense
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CreatorId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        public SplitType SplitType { get; set; }

        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Navigation property for participants in this shared expense.
        /// </summary>
        public ICollection<ExpenseParticipant> Participants { get; set; }
            = new List<ExpenseParticipant>();
    }
}