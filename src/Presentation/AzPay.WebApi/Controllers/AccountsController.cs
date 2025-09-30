using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.EmailDTOs;
using AzPay.Application.DTOs.UserDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using AzPay.Persistence.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace AzPay.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private IUserService _userService { get; }
        private readonly IDistributedCache _cache;
        private UserManager<Domain.Entities.User> _userManager;
        private readonly IEmailService _emailService;
        private readonly IOtpService _otpService;
        private readonly IDatabase _db;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountsController(IUserService userService, IDistributedCache cache,UserManager<User>userManager,
            IEmailService emailService, IOtpService otpService, IConnectionMultiplexer redis, RoleManager<IdentityRole> roleManager)
        {
            _userService = userService;
            _cache = cache;
            _userManager = userManager;
            _emailService= emailService;
            _otpService = otpService;
            _db=redis.GetDatabase();
            _roleManager = roleManager;


        }
        [HttpPost("create")]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var result = await _userService.RegisterAsync(dto);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpPost("login")]
        [ProducesResponseType(typeof(BaseResponse<TokenResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var result = await _userService.Login(dto);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("refresh token")]
        [Authorize]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest dto)
        {
            var result = await _userService.RefreshTokenAsync(dto);
            return StatusCode((int)result.StatusCode, result);
        }
        /* [HttpPost("logout")]
         [Authorize]
         public async Task<IActionResult> Logout([FromServices] IDistributedCache cache)
         {
             var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
             if (string.IsNullOrEmpty(token))
                 return BadRequest("Token not found");

             var options = new DistributedCacheEntryOptions
             {
                 AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60) 
             };

             await cache.SetStringAsync($"blacklist_{token}", "true", options);
             return Ok(new { message = "Logged out successfully" });
         }*/
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(
     [FromServices] IDistributedCache cache,
     [FromServices] UserManager<User> userManager)
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
                return BadRequest("Token not found");

            // Access Token-i blacklist-ə əlavə et
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60) // Access token müddəti qədər
            };
            await cache.SetStringAsync($"blacklist_access_{token}", "true", options);

            // User-i tap (id-ni claim-lərdən oxuya bilərik)
            var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("id")?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                var user = await userManager.FindByIdAsync(userId);
                if (user != null && !string.IsNullOrEmpty(user.RefreshToken))
                {
                    // Refresh token-i də blacklist-ə at
                    var refreshOptions = new DistributedCacheEntryOptions
                    {
                        AbsoluteExpiration = user.ExpiryDate // refresh token expiry ilə uyğun
                    };

                    await cache.SetStringAsync($"blacklist_refresh_{user.RefreshToken}", "true", refreshOptions);

                    // DB-də refresh tokeni silmək də yaxşı təcrübədir
                    user.RefreshToken = null;
                    user.ExpiryDate = null;
                    await userManager.UpdateAsync(user);
                }
            }

            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("confirm-email")]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(BaseResponse<string>), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto dto)
        {
            
            var isValid = await _otpService.VerifyOtpByEmailAsync(dto.Email, dto.OtpCode);
            if (!isValid)
                return BadRequest(new BaseResponse<string>("Invalid or expired OTP", HttpStatusCode.BadRequest));

            
            var pendingData = await _db.StringGetAsync($"pendinguser:{dto.Email}");
            if (pendingData.IsNullOrEmpty)
                return NotFound(new BaseResponse<string>("Pending registration not found", HttpStatusCode.NotFound));

            var pendingUser = JsonSerializer.Deserialize<PendingUserDto>(pendingData);

           
            var newUser = new User
            {
                UserName = pendingUser.Email,
                Email = pendingUser.Email,
                FullName = pendingUser.FullName,
                PhoneNumber = pendingUser.PhoneNumber,
                PersonalNO = pendingUser.PersonalNO,
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(newUser, pendingUser.Password);

            
            var defaultRole = "User";
            if (!await _roleManager.RoleExistsAsync(defaultRole))
                await _roleManager.CreateAsync(new IdentityRole(defaultRole));

            await _userManager.AddToRoleAsync(newUser, defaultRole);

            
            await _db.KeyDeleteAsync($"pendinguser:{dto.Email}");

            return Ok(new BaseResponse<string>("Email confirmed successfully. User created.", HttpStatusCode.OK));
        }
        [HttpGet("get-all")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _userService.GetAllAsync(pageNumber, pageSize);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("get-by-id/{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> GetById(string id)
        {
            var response = await _userService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _userService.DeleteAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }




    }
}
