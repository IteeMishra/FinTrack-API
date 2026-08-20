using FinTrack_API.Interfaces;
using FinTrack_API.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SharedExpensesController : ControllerBase
    {
        private readonly IBalanceCalculationService _balanceCalculationService;

        public SharedExpensesController(
            IBalanceCalculationService balanceCalculationService)
        {
            _balanceCalculationService =
                balanceCalculationService
                ?? throw new ArgumentNullException(nameof(balanceCalculationService));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> CreateSharedExpense(
            [FromBody] CreateSharedExpenseRequest request)
        {
            try
            {
                var sharedExpense =
                    await _balanceCalculationService
                        .CreateSharedExpenseAsync(request);

                return CreatedAtAction(
                    nameof(GetUserBalances),
                    new { userId = request.CreatorId },
                    sharedExpense);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("balances/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetUserBalances(int userId)
        {
            try
            {
                var balances =
                    await _balanceCalculationService
                        .GetUserBalancesAsync(userId);

                return Ok(balances);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}