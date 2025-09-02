using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AzPay.WebApi.Controllers
{
    using AzPay.Application.Abstracts.Services;
    using AzPay.Application.DTOs.TradeDTOs;
    using AzPay.Domain.Enums;
    using AzPay.Persistence.Services;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Token ilə qorunur
    public class TradesController : ControllerBase
    {
        private readonly ITradeService _tradeService;

        public TradesController(ITradeService tradeService)
        {
            _tradeService = tradeService;
        }

        // POST: api/trades
        [HttpPost]
        public async Task<IActionResult> ExecuteTrade([FromBody] TradeRequestDto dto)
        {
            // Token-dan userId almaq
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token.");

            try
            {
                var result = await _tradeService.ExecuteTradeAsync(userId, dto);

                if (result.Status == TradeStatus.Failed)
                    return BadRequest(new { message = "Trade failed (balance or portfolio issue)." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/trades
        [HttpGet]
        public async Task<IActionResult> GetMyTrades()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token.");

            var trades = await _tradeService.GetMyTradesAsync(userId);
            return Ok(trades);
        }
        [HttpPost("add-funds")]
        public async Task<IActionResult> AddFunds([FromBody] AddFundsRequestDto dto)
        {
            // Token-dan userId almaq
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token.");

            try
            {
                await _tradeService.AddFundsAsync(userId, dto);
                return Ok(new { message = "Funds added successfully to trading balance." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

}
