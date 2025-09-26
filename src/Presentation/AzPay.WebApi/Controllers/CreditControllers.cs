using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CreditDTOs;
using AzPay.Application.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AzPay.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreditsController : ControllerBase
    {
        private readonly ICreditService _creditService;

        public CreditsController(ICreditService creditService)
        {
            _creditService = creditService;
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Policy = Permissions.Credit.Delete)]
        public async Task<IActionResult> DeleteCredit(Guid id)
        {
            var result = await _creditService.DeleteAsync(id);

            if (!result.Success || result.Data == false)
            {
                return NotFound(new { message = result.Message ?? "Credit not found" });
            }

            return Ok(new { message = "Credit deleted successfully" });
        }

        [HttpPut("Update")]
        [Authorize(Policy = Permissions.Credit.Update)]
        public async Task<IActionResult> UpdateCredit([FromBody] CreditUpdateDto dto)
        {
            var result = await _creditService.UpdateAsync(dto);

            if (!result.Success || result.Data == null)
            {
                return NotFound(new { message = result.Message ?? "Credit not found" });
            }

            return Ok(new { message = "Credit updated successfully" });
        }

        [HttpGet("get-all")]
        [Authorize(Policy = Permissions.Credit.GetAll)]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _creditService.GetAllAsync(pageNumber, pageSize);
            return StatusCode((int)response.StatusCode, response);
        }


        [HttpGet("{id:guid}")]
        [Authorize(Policy = Permissions.Credit.GetById)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var credit = await _creditService.GetByIdAsync(id);
            if (credit == null)
                return NotFound(new { message = "Credit not found" });

            return Ok(credit);
        }

        [HttpGet("user/{userId}")]
        [Authorize(Policy = Permissions.Credit.GetByUserId)]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            var credits = await _creditService.GetByUserIdAsync(userId);
            return Ok(credits);
        }
        [HttpPost("Create")]
        [Authorize(Policy = Permissions.Credit.Create)]
        public async Task<IActionResult> Create([FromBody] CreditCreateDto dto)
        {
            var creditResponse = await _creditService.CreateAsync(dto);

            if (!creditResponse.Success || creditResponse.Data == null)
            {
                return BadRequest(creditResponse.Message);
            }

            return Ok(new
            {
                message = "Credit created successfully",
                creditId = creditResponse.Data.Id
            });
        }
        [HttpPost("pay")]
        [Authorize]
        public async Task<IActionResult> PayCredit([FromBody] CreditPaymentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _creditService.PayCreditAsync(dto, userId);
            return StatusCode((int)result.StatusCode, result);
        }

    }
}
