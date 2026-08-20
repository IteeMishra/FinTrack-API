using FinTrack_API.Interfaces;
using FinTrack_API.Models;
using FinTrack_API.Models.DTOs;
using FinTrack_API.Models.Enums;
using FinTrack_API.Services;
using Moq;
using Xunit;

namespace FinTrack_API.Tests.Services
{
    public class BalanceCalculationServiceTests
    {
        private readonly Mock<ISharedExpenseRepository> _mockRepository;
        private readonly BalanceCalculationService _service;

        public BalanceCalculationServiceTests()
        {
            _mockRepository = new Mock<ISharedExpenseRepository>();
            _service = new BalanceCalculationService(_mockRepository.Object);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_EqualSplit_CalculatesSharesCorrectly()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Dinner",
                TotalAmount = 120.00m,
                SplitType = SplitType.Equal,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1 },
                    new ParticipantShare { UserId = 2 },
                    new ParticipantShare { UserId = 3 }
                }
            };

            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<SharedExpense>()))
                .ReturnsAsync((SharedExpense se) => se);

            var result = await _service.CreateSharedExpenseAsync(request);

            Assert.NotNull(result);
            Assert.Equal(120.00m, result.TotalAmount);
            Assert.Equal(3, result.Participants.Count);
            Assert.Equal(40.00m, result.Participants.First(p => p.UserId == 1).ShareAmount);
            Assert.Equal(40.00m, result.Participants.First(p => p.UserId == 2).ShareAmount);
            Assert.Equal(40.00m, result.Participants.First(p => p.UserId == 3).ShareAmount);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_EqualSplit_HandlesRoundingCorrectly()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Groceries",
                TotalAmount = 100.00m,
                SplitType = SplitType.Equal,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1 },
                    new ParticipantShare { UserId = 2 },
                    new ParticipantShare { UserId = 3 }
                }
            };

            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<SharedExpense>()))
                .ReturnsAsync((SharedExpense se) => se);

            var result = await _service.CreateSharedExpenseAsync(request);

            Assert.NotNull(result);
            var totalShares = result.Participants.Sum(p => p.ShareAmount);

            Assert.Equal(100.00m, totalShares);
            Assert.Equal(33.34m, result.Participants.First(p => p.UserId == 1).ShareAmount);
            Assert.Equal(33.33m, result.Participants.First(p => p.UserId == 2).ShareAmount);
            Assert.Equal(33.33m, result.Participants.First(p => p.UserId == 3).ShareAmount);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_CustomSplit_AssignsCustomAmountsCorrectly()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Shopping",
                TotalAmount = 100.00m,
                SplitType = SplitType.Custom,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1, CustomAmount = 50.00m },
                    new ParticipantShare { UserId = 2, CustomAmount = 30.00m },
                    new ParticipantShare { UserId = 3, CustomAmount = 20.00m }
                }
            };

            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<SharedExpense>()))
                .ReturnsAsync((SharedExpense se) => se);

            var result = await _service.CreateSharedExpenseAsync(request);

            Assert.NotNull(result);
            Assert.Equal(50.00m, result.Participants.First(p => p.UserId == 1).ShareAmount);
            Assert.Equal(30.00m, result.Participants.First(p => p.UserId == 2).ShareAmount);
            Assert.Equal(20.00m, result.Participants.First(p => p.UserId == 3).ShareAmount);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_CustomSplit_ThrowsException_WhenAmountsDontMatch()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Invalid Split",
                TotalAmount = 100.00m,
                SplitType = SplitType.Custom,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1, CustomAmount = 40.00m },
                    new ParticipantShare { UserId = 2, CustomAmount = 30.00m },
                    new ParticipantShare { UserId = 3, CustomAmount = 20.00m }
                }
            };

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateSharedExpenseAsync(request)
            );

            Assert.Contains("Sum of custom amounts", exception.Message);
            Assert.Contains("must equal total amount", exception.Message);
        }

        [Fact]
        public async Task GetUserBalancesAsync_SingleExpense_CalculatesBalancesCorrectly()
        {
            var userId = 1;

            var participants = new List<ExpenseParticipant>
            {
                new ExpenseParticipant
                {
                    UserId = 1,
                    ShareAmount = 40.00m,
                    SharedExpense = new SharedExpense
                    {
                        Id = 1,
                        CreatorId = 1,
                        TotalAmount = 120.00m,
                        Participants = new List<ExpenseParticipant>
                        {
                            new ExpenseParticipant { UserId = 1, ShareAmount = 40.00m },
                            new ExpenseParticipant { UserId = 2, ShareAmount = 40.00m },
                            new ExpenseParticipant { UserId = 3, ShareAmount = 40.00m }
                        }
                    }
                }
            };

            _mockRepository.Setup(r => r.GetParticipantsByUserIdAsync(userId))
                .ReturnsAsync(participants);

            var result = await _service.GetUserBalancesAsync(userId);

            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            Assert.Equal(2, result.OwedToMe.Count);
            Assert.Equal(80.00m, result.TotalOwedToMe);
            Assert.Equal(0, result.IOwe.Count);
            Assert.Equal(0.00m, result.TotalIOwe);
            Assert.Equal(80.00m, result.NetBalance);
        }

        [Fact]
        public async Task GetUserBalancesAsync_MultipleExpenses_CalculatesNetBalancesCorrectly()
        {
            var userId = 1;

            var participants = new List<ExpenseParticipant>
            {
                new ExpenseParticipant
                {
                    UserId = 1,
                    ShareAmount = 40.00m,
                    SharedExpense = new SharedExpense
                    {
                        Id = 1,
                        CreatorId = 1,
                        Participants = new List<ExpenseParticipant>
                        {
                            new ExpenseParticipant { UserId = 1, ShareAmount = 40.00m },
                            new ExpenseParticipant { UserId = 2, ShareAmount = 40.00m }
                        }
                    }
                },
                new ExpenseParticipant
                {
                    UserId = 1,
                    ShareAmount = 10.00m,
                    SharedExpense = new SharedExpense
                    {
                        Id = 2,
                        CreatorId = 2,
                        Participants = new List<ExpenseParticipant>
                        {
                            new ExpenseParticipant { UserId = 1, ShareAmount = 10.00m },
                            new ExpenseParticipant { UserId = 2, ShareAmount = 20.00m }
                        }
                    }
                }
            };

            _mockRepository.Setup(r => r.GetParticipantsByUserIdAsync(userId))
                .ReturnsAsync(participants);

            var result = await _service.GetUserBalancesAsync(userId);

            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            Assert.Single(result.OwedToMe);
            Assert.Equal(40.00m, result.TotalOwedToMe);
            Assert.Single(result.IOwe);
            Assert.Equal(10.00m, result.TotalIOwe);
            Assert.Equal(30.00m, result.NetBalance);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_ThrowsException_WhenTotalAmountIsZero()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Invalid Amount",
                TotalAmount = 0.00m,
                SplitType = SplitType.Equal,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1 },
                    new ParticipantShare { UserId = 2 }
                }
            };

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateSharedExpenseAsync(request)
            );

            Assert.Contains("Total amount must be greater than zero", exception.Message);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_ThrowsException_WhenLessThanTwoParticipants()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Not Enough Participants",
                TotalAmount = 50.00m,
                SplitType = SplitType.Equal,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1 }
                }
            };

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateSharedExpenseAsync(request)
            );

            Assert.Contains("At least 2 participants are required", exception.Message);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_ThrowsException_WhenDuplicateParticipants()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Duplicate Users",
                TotalAmount = 60.00m,
                SplitType = SplitType.Equal,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1 },
                    new ParticipantShare { UserId = 2 },
                    new ParticipantShare { UserId = 1 }
                }
            };

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateSharedExpenseAsync(request)
            );

            Assert.Contains("Duplicate participants are not allowed", exception.Message);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_SetsCreatorAsPaid()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Test Payment Status",
                TotalAmount = 90.00m,
                SplitType = SplitType.Equal,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1 },
                    new ParticipantShare { UserId = 2 },
                    new ParticipantShare { UserId = 3 }
                }
            };

            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<SharedExpense>()))
                .ReturnsAsync((SharedExpense se) => se);

            var result = await _service.CreateSharedExpenseAsync(request);

            Assert.True(result.Participants.First(p => p.UserId == 1).IsPaid);
            Assert.False(result.Participants.First(p => p.UserId == 2).IsPaid);
            Assert.False(result.Participants.First(p => p.UserId == 3).IsPaid);
        }

        [Fact]
        public async Task GetUserBalancesAsync_ThrowsException_WhenUserIdIsInvalid()
        {
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GetUserBalancesAsync(0)
            );

            Assert.Contains("Invalid user ID", exception.Message);
        }

        [Fact]
        public async Task CreateSharedExpenseAsync_CustomSplit_ThrowsException_WhenAmountIsNegative()
        {
            var request = new CreateSharedExpenseRequest
            {
                CreatorId = 1,
                Description = "Negative Amount",
                TotalAmount = 100.00m,
                SplitType = SplitType.Custom,
                Participants = new List<ParticipantShare>
                {
                    new ParticipantShare { UserId = 1, CustomAmount = 60.00m },
                    new ParticipantShare { UserId = 2, CustomAmount = -10.00m },
                    new ParticipantShare { UserId = 3, CustomAmount = 50.00m }
                }
            };

            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateSharedExpenseAsync(request)
            );

            Assert.Contains("Custom amount must be specified and greater than zero", exception.Message);
        }
    }
}
