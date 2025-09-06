using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AzPay.WebApi.Controllers
{
    using AzPay.Application.Abstracts.Services;
    using AzPay.Application.DTOs.TradeDTOs;
    using AzPay.Application.Shared;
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
        [Authorize]
        public async Task<IActionResult> GetMyTrades()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token.");

            var trades = await _tradeService.GetMyTradesAsync(userId);
            return Ok(trades);
        }
        [HttpPost("add-from-card")]
        [Authorize]
        public async Task<IActionResult> AddFromCard(AddFundsFromCardDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _tradeService.AddFundsFromCardAsync(userId, dto);
            return Ok(new { success = result });
        }

        [HttpPost("add-from-bank")]
        [Authorize]
        public async Task<IActionResult> AddFromBank(AddFundsFromBankDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var result = await _tradeService.AddFundsFromBankAsync(userId, dto);
            return Ok(new { success = result });
        }
        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Card.GetAll)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _tradeService.DeleteTradeAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _tradeService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _tradeService.GetAllAsync();
            return StatusCode((int)response.StatusCode, response);
        }
    }

}
