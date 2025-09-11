using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.BankAccountDTOs;
using AzPay.Application.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace AzPay.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankAccountsController : ControllerBase
    {
        private readonly IBankAccountService _bankAccountService;

        public BankAccountsController(IBankAccountService bankAccountService)
        {
            _bankAccountService = bankAccountService;
        }

        [HttpPost]
        [Authorize(Policy = Permissions.BankAccount.Create)]
        public async Task<IActionResult> Create([FromBody] BankAccountCreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.UserId))
            {
                return BadRequest("UserId is required.");
            }

            var bankAccount = await _bankAccountService.CreateAsync(dto);

            if (!bankAccount.Success || bankAccount.Data == null)
            {
                return BadRequest(bankAccount.Message);
            }

            // Sadəcə IBAN-ı geri qaytarır
            return Ok(new
            {
                bankAccount.Data.Id,
                bankAccount.Data.IBAN,
                bankAccount.Data.UserId,
                bankAccount.Data.CreatedAt
            });
        }

        [HttpDelete]
        [Authorize(Policy = Permissions.BankAccount.Delete)] // Admin/Moderator
        public async Task<IActionResult> Delete([FromBody] BankAccountDeleteDto dto)
        {
            if (dto == null || dto.Id == Guid.Empty)
            {
                return BadRequest("Bank account Id is required.");
            }

            var result = await _bankAccountService.DeleteAsync(dto);

            if (!result.Success || result.Data == false)
            {
                return NotFound(result.Message ?? "Bank account not found.");
            }

            return Ok("Bank account deleted successfully.");
        }

        [HttpGet]
        [Authorize(Policy = Permissions.BankAccount.GetAll)] // Admin/Moderator
        public async Task<IActionResult> GetAll()
        {
            var response = await _bankAccountService.GetAllAsync();
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.BankAccount.GetById)] // Admin/Moderator
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _bankAccountService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("ByUser/{userId}")]
        [Authorize(Policy = Permissions.BankAccount.GetAllByUserId)] // Admin/Moderator
        public async Task<IActionResult> GetByUserId(string userId)
        {
            var response = await _bankAccountService.GetByUserIdAsync(userId);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPost("Withdraw")]
        [Authorize(Policy = Permissions.BankAccount.Withdraw)]
        public async Task<IActionResult> Withdraw([FromBody] BankAccountWithdrawDto dto)
        {
            var userId = User.FindFirst("nameid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new BaseResponse<string>("User not found in token", false, HttpStatusCode.Unauthorized));

            // Servis özü userId ilə yoxlayır
            var response = await _bankAccountService.WithdrawAsync(userId, dto);

            // Əgər account user-a aid deyilsə, NotFound qaytaracaq
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPost("order-card")]
        [Authorize]
        public async Task<IActionResult> OrderCard(BankAccountOrderCardDto dto)
        {
            // Token-dən userId oxunur
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _bankAccountService.OrderCardAsync(dto, userId);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("approve")]
        [Authorize(Policy = Permissions.Card.ApproveCard)]
        public async Task<IActionResult> ApproveCard([FromBody] BankAccountApproveCardDto dto)
        {
            var result = await _bankAccountService.ApproveCardAsync(dto);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpPost("{accountId}/freeze")]
        [Authorize(Policy = Permissions.BankAccount.Freeze)]
        public async Task<IActionResult> FreezeBankAccount(Guid accountId)
        {
            var result = await _bankAccountService.FreezeBankAccountAsync(accountId);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("{accountId}/unfreeze")]
        [Authorize(Policy = Permissions.BankAccount.UnFreeze)]
        public async Task<IActionResult> UnfreezeBankAccount(Guid accountId)
        {
            var result = await _bankAccountService.UnfreezeBankAccountAsync(accountId);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpGet("my")]
        [Authorize] // yalnız login olmuş istifadəçi görə bilsin
        public async Task<IActionResult> GetMyBankAccounts()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not found in token.");

            var result = await _bankAccountService.GetMyBankAccountsAsync(userId);
            return StatusCode((int)result.StatusCode, result);
        }
    }
}

