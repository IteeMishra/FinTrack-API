using FinTrack_API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTrack_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Transaction table
        public DbSet<Transaction> Transactions { get; set; }

        // Shared Expense table
        public DbSet<SharedExpense> SharedExpenses { get; set; }

        // Expense Participant table
        public DbSet<ExpenseParticipant> ExpenseParticipants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----------------------------------------
            // Transaction configuration
            // ----------------------------------------

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Amount)
                      .HasPrecision(18, 2);

                entity.HasIndex(t => t.UserId);
            });


            // ----------------------------------------
            // Shared Expense configuration
            // ----------------------------------------

            modelBuilder.Entity<SharedExpense>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.TotalAmount)
                      .HasPrecision(18, 2);

                entity.HasIndex(e => e.CreatorId);

                entity.HasIndex(e => e.CreatedAt);

                entity.HasMany(e => e.Participants)
                      .WithOne(p => p.SharedExpense)
                      .HasForeignKey(p => p.SharedExpenseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });


            // ----------------------------------------
            // Expense Participant configuration
            // ----------------------------------------

            modelBuilder.Entity<ExpenseParticipant>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.ShareAmount)
                      .HasPrecision(18, 2);

                entity.HasIndex(p => p.UserId);

                entity.HasIndex(
                    p => new
                    {
                        p.SharedExpenseId,
                        p.UserId
                    })
                    .IsUnique();
            });
        }
    }
}