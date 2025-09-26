using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.DepositAccountDTOs;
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
    public class DepositAccountController : ControllerBase
    {
        private readonly IDepositService _depositService;

        public DepositAccountController(IDepositService depositService)
        {
            _depositService = depositService;
        }

       
        [HttpPost("create")]
        [Authorize] 
        public async Task<IActionResult> CreateDeposit([FromBody] DepositAccountCreateDto dto)
        {
            // 🔑 Token-dən userId götür
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("İstifadəçi tapılmadı");

            var response = await _depositService.CreateDepositAsync(dto, userId);

            if (response.StatusCode == HttpStatusCode.Created)
                return Created("", response);

            return StatusCode((int)response.StatusCode, response);
        }
        [HttpPost("{depositId}/withdraw")]
        [Authorize]
        public async Task<IActionResult> WithdrawDeposit(Guid depositId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("İstifadəçi tapılmadı");

            var response = await _depositService.WithdrawDepositAsync(depositId, userId);

            if (response.StatusCode == HttpStatusCode.OK)
                return Ok(response);

            return StatusCode((int)response.StatusCode, response);
        }
        [HttpGet("all")]
        [Authorize(Policy = Permissions.DepositAccount.GetAllDeposits)]
        public async Task<IActionResult> GetAllDeposits([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _depositService.GetAllDepositsAsync(pageNumber, pageSize);
            return StatusCode((int)response.StatusCode, response);
        }


        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.DepositAccount.GetDepositById)]
        public async Task<IActionResult> GetDepositById(Guid id)
        {
            var response = await _depositService.GetDepositByIdAsync(id);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound(response);

            return Ok(response);
        }

        [HttpGet("user")]
        [Authorize(Policy = Permissions.DepositAccount.GetDepositsByUserId)]
        public async Task<IActionResult> GetUserDeposits()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("İstifadəçi tapılmadı");

            var response = await _depositService.GetDepositsByUserIdAsync(userId);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound(response);

            return Ok(response);
        }
        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> GetMyDeposits()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("İstifadəçi tapılmadı");

            var response = await _depositService.GetMyDepositsAsync(userId);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound(response);

            return Ok(response);
        }

    }

}
