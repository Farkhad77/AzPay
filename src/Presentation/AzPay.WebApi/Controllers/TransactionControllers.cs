using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AzPay.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _transactionService.GetAllAsync();
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _transactionService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("by-card/{cardId}")]
        [Authorize(Policy = Permissions.Transaction.GetByCardId)]
        public async Task<IActionResult> GetByCardId(Guid cardId)
        {
            var response = await _transactionService.GetByCardIdAsync(cardId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("my/by-card/{cardId}")]
        [Authorize]
        public async Task<IActionResult> GetMyTransactionsByCardId(Guid cardId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found ");

            var response = await _transactionService.GetMyTransactionsByCardIdAsync(cardId, userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("by-account/{accountId}")]
        [Authorize(Policy =Permissions.Transaction.GetByAccountId)]
        public async Task<IActionResult> GetByAccountId(Guid accountId)
        {
            var response = await _transactionService.GetByAccountIdAsync(accountId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("my/by-account/{accountId}")]
        [Authorize] // sadəcə authenticated user
        public async Task<IActionResult> GetMyTransactionsByAccountId(Guid accountId)
        {
            // Token-dən userId götür
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token");

            var response = await _transactionService.GetMyTransactionsByAccountIdAsync(accountId, userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("by-user/{userId}")]
        [Authorize(Policy = Permissions.Transaction.GetByUserId)]
        public async Task<IActionResult> GetTransactionsByUserId(string userId)
        {
            var response = await _transactionService.GetTransactionsByUserIdAsync(userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPost("transfer/account")]
        [Authorize] // istifadəçi öz hesabından göndərir
        public async Task<IActionResult> TransferAccountToAccount([FromBody] TransactionBankAccountTransferDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var response = await _transactionService.TransferAccountToAccountAsync(dto, userId);
            return StatusCode((int)response.StatusCode, response);
        }

        // --- Carddan Carda Transfer ---
        [HttpPost("transfer/card")]
        [Authorize]
        public async Task<IActionResult> TransferCardToCard([FromBody] TransactionCardTransferDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var response = await _transactionService.TransferCardToCardAsync(dto, userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPost("withdraw")]
        [Authorize]
        public async Task<IActionResult> Withdraw([FromBody] TransactionCardWithdrawDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var response = await _transactionService.CardWithdrawAsync(dto, userId);

            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPost("deposit/bankaccount")]
        [Authorize]
        public async Task<IActionResult> DepositToBankAccount([FromBody] TransactionDepositBankAccountDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var response = await _transactionService.DepositToBankAccountAsync(dto, userId);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost("deposit/card")]
        [Authorize]
        public async Task<IActionResult> DepositToCard([FromBody] TransactionDepositCardDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var response = await _transactionService.DepositToCardAsync(dto, userId);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
