using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AzPay.WebApi.Controllers
{
   [ApiController]
   [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly ICardService _cardService;

        public CardsController(ICardService cardService)
        {
            _cardService = cardService;
        }

        [HttpGet("get-all")]
        [Authorize(Policy = Permissions.Card.GetAll)]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _cardService.GetAllAsync(pageNumber, pageSize);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Card.GetById)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _cardService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("by-bankaccount/{bankAccountId:guid}")]
        [Authorize(Policy = Permissions.Card.GetCardByAccountId)]
        public async Task<IActionResult> GetByBankAccountId(Guid bankAccountId)
        {
            var response = await _cardService.GetByBankAccountIdAsync(bankAccountId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("by-user")]
        [Authorize(Policy = Permissions.Card.GetCardByUserId)]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            var response = await _cardService.GetByUserIdAsync(userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("my-cards")]
        [Authorize] 
        public async Task<IActionResult> GetMyCards()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
           

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User ID not found in token" });

            var response = await _cardService.GetMyCardsAsync(userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("by-number/{cardNumber}")]
        [Authorize(Policy = Permissions.Card.GetCardByCardNumber)]
        public async Task<IActionResult> GetByCardNumber(string cardNumber)
        {
            var response = await _cardService.GetByCardNumberAsync(cardNumber);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Card.Delete)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _cardService.DeleteAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPut("block/{cardId:guid}")]
        [Authorize(Policy = Permissions.Card.BlockCard)]
        public async Task<IActionResult> Block(Guid cardId)
        {
            var response = await _cardService.BlockAsync(cardId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPut("block-my-card/{cardId:guid}")]
        [Authorize]
        public async Task<IActionResult> BlockMyCard(Guid cardId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User ID not found in token" });

            var response = await _cardService.BlockMyCardAsync(cardId, userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPut("{cardId:guid}/update-pin")]
        [Authorize]
        public async Task<IActionResult> UpdatePin(Guid cardId, [FromBody] CardUpdateDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "User ID not found in token" });

            var response = await _cardService.UpdatePinCodeAsync(cardId, userId, dto.NewPinCode);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("{cardId}/transactions")]
        [Authorize] // Token tələb olunur
        public async Task<IActionResult> GetMyCardTransactions(Guid cardId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not identified");

            var response = await _cardService.GetMyCardTransactionsAsync(cardId, userId);

            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("{cardId}/transactions/admin")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetCardTransactionsForAdmin(Guid cardId, int pageNumber = 1, int pageSize = 10)
        {
            var response = await _cardService.GetCardTransactionsForAdminAsync(cardId, pageNumber, pageSize);

            return StatusCode((int)response.StatusCode, response);
        }


    }
}
