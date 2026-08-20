using System.ComponentModel.DataAnnotations;
using FinTrack_API.Models.Enums;

namespace FinTrack_API.Models.DTOs
{
    /// <summary>
    /// Request model for creating a shared expense.
    /// </summary>
    public class CreateSharedExpenseRequest
    {
        [Required]
        public int CreatorId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than zero.")]
        public decimal TotalAmount { get; set; }

        [Required]
        public SplitType SplitType { get; set; }

        [Required]
        [MinLength(2, ErrorMessage = "At least 2 participants are required.")]
        public List<ParticipantShare> Participants { get; set; } = new List<ParticipantShare>();
    }

    /// <summary>
    /// Represents a participant's share in the expense request.
    /// </summary>
    public class ParticipantShare
    {
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// Custom amount for this participant
        /// (only used when Split Type is Custom).
        /// </summary>
        public decimal? CustomAmount { get; set; }
    }
}