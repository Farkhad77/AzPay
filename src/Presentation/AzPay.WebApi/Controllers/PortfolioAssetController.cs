using AzPay.Application.Abstracts.Services;
using AzPay.Application.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;



namespace AzPay.WebApi.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class PortfolioAssetsController : ControllerBase
        {
            private readonly IPortfolioAssetService _portfolioAssetService;

            public PortfolioAssetsController(IPortfolioAssetService portfolioAssetService)
            {
                _portfolioAssetService = portfolioAssetService;
            }

            [HttpGet("get-all")]
            [Authorize(Policy = Permissions.Card.GetAll)]
             public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
            {
                var response = await _portfolioAssetService.GetAllAsync(pageNumber, pageSize);
                return StatusCode((int)response.StatusCode, response);
            }

            [HttpGet("{id:guid}")]
            [Authorize(Policy = Permissions.Card.GetAll)]
            public async Task<IActionResult> GetById(Guid id)
            {
                var response = await _portfolioAssetService.GetByIdAsync(id);
                return StatusCode((int)response.StatusCode, response);
            }

            [HttpGet("by-user/{userId}")]
            [Authorize(Policy = Permissions.Card.GetAll)]
            public async Task<IActionResult> GetByUserId(string userId)
            {
                var response = await _portfolioAssetService.GetByUserIdAsync(userId);
                return StatusCode((int)response.StatusCode, response);
            }

            [HttpGet("my-portfolio")]
            [Authorize]
            public async Task<IActionResult> GetMyPortfolio()
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User ID not found in token" });

                var response = await _portfolioAssetService.GetMyPortfolioAsync(userId);
                return StatusCode((int)response.StatusCode, response);
            }
        }
    }



