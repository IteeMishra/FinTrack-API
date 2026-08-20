using System.ComponentModel.DataAnnotations;

namespace FinTrack_API.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}