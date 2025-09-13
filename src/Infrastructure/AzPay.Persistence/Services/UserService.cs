using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.UserDTOs;
using AzPay.Application.Shared.Settings;
using AzPay.Application.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using AzPay.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using AzPay.Application.DTOs.TradeDTOs;
using AzPay.Domain.Enums;
using AzPay.Persistence.Contexts;
using AzPay.Application.DTOs.EmailDTOs;
using System.Text.Json;
using StackExchange.Redis;

namespace AzPay.Persistence.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly JWTSettings _jwtSetting;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IRoleService _roleService;
        private readonly AzPayDbContext _context;
        private readonly IOtpService _otpService;
        private readonly IDatabase _db;

        public UserService(UserManager<User> userManager, SignInManager<User> signInManager,
            IOptions<JWTSettings> jwtSetting,
            RoleManager<IdentityRole> roleManager, IRoleService roleService,
            AzPayDbContext context,
            IOtpService otpService,
             IConnectionMultiplexer redis
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSetting = jwtSetting.Value;
            _roleManager = roleManager;
            _roleService = roleService;
            _context = context;
            _otpService = otpService;
            _db = redis.GetDatabase();

        }

        public async Task<BaseResponse<string>> RegisterAsync(UserRegisterDto dto)
        {
            // Email yoxla
            var existEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existEmail != null)
                return new BaseResponse<string>("This account already exists", HttpStatusCode.BadRequest);

            // Phone yoxla
            var existPhone = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == dto.PhoneNumber);
            if (existPhone != null)
                return new BaseResponse<string>("This phone number is already registered", HttpStatusCode.BadRequest);

            // PersonalNo yoxla
            var existPersonalNo = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PersonalNO == dto.PersonalNO);
            if (existPersonalNo != null)
                return new BaseResponse<string>("This personal number is already registered", HttpStatusCode.BadRequest);

            // Pending user Redis-ə yaz
            var pendingUser = new PendingUserDto
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PersonalNO = dto.PersonalNO,
                Password = dto.Password
            };

            var jsonData = JsonSerializer.Serialize(pendingUser);
            await _db.StringSetAsync($"pendinguser:{dto.Email}", jsonData, TimeSpan.FromMinutes(10));

            // OTP göndər
            await _otpService.GenerateOtpByEmailAsync(dto.Email);

            return new BaseResponse<string>("OTP sent to your email. Please confirm.", HttpStatusCode.OK);
        }


        public async Task<BaseResponse<TokenResponse>> Login(UserLoginDto dto)
        {
            var existedEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existedEmail is null)
            {
                return new("Email or password is wrong.", null, HttpStatusCode.NotFound);
            }

            // Email təsdiqlənməyibsə
            if (!existedEmail.EmailConfirmed)
            {
                return new("Please confirm your email before logging in.", null, HttpStatusCode.BadRequest);
            }

            // Password yoxlamasını əlavə etmək tövsiyə olunur
            var passwordValid = await _userManager.CheckPasswordAsync(existedEmail, dto.Password);
            if (!passwordValid)
            {
                return new("Email or password is wrong.", null, HttpStatusCode.BadRequest);
            }

            // Last login vaxtını yenilə
            existedEmail.LastLoginDate = DateTime.UtcNow;
            await _userManager.UpdateAsync(existedEmail);

            var token = await GenerateTokensAsync(existedEmail);
            return new("Token generated", token, HttpStatusCode.OK);
        }

        private async Task<TokenResponse> GenerateTokensAsync(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSetting.SecretKey);

            // İstifadəçinin rollarını al
            var userRoles = await _userManager.GetRolesAsync(user);

            // Əsas claim-lər
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Email, user.Email!),
        //new Claim("email", user.Email!), // <-- sadə email
    
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            // Rolları JWT-yə əlavə et
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var permissions = _roleService.GetPermissionsByRoles(userRoles.ToList());
            foreach (var permission in permissions)
            {
                claims.Add(new Claim("permission", permission));
            }

            // Token ayarları
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSetting.ExpiryMinutes),
                Issuer = _jwtSetting.Issuer,
                Audience = _jwtSetting.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            // Token və refresh token yarat
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);

            var refreshToken = GenerateRefreshToken();
            var refreshTokenExpiryDate = DateTime.UtcNow.AddHours(2);

            user.RefreshToken = refreshToken;
            user.ExpiryDate = refreshTokenExpiryDate;
            await _userManager.UpdateAsync(user);

            return new TokenResponse
            {
                Token = jwt,
                RefreshToken = refreshToken,
                ExpireDate = tokenDescriptor.Expires!.Value
            };
        }
        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = false, // Token-in vaxtını yoxlama
                ValidIssuer = _jwtSetting.Issuer,
                ValidAudience = _jwtSetting.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSetting.SecretKey))
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                    !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                    return null;

                return principal;
            }
            catch
            {
                return null;
            }
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }


        public async Task<BaseResponse<TokenResponse>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var principal = GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null)
                return new("Invalid access token", null, HttpStatusCode.Unauthorized);

            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId!);

            if (user == null)
                return new("User not found", null, HttpStatusCode.NotFound);

            // 🔐 Refresh token Redis-də qara siyahıdadırsa
            //if (await _redisCacheService.ExistsAsync($"blacklist:refresh:{request.RefreshToken}"))
               // return new("Refresh token is blacklisted", null, HttpStatusCode.Unauthorized);

            // 🔐 Refresh token DB-də səhvdirsə və ya vaxtı keçibsə
            if (user.RefreshToken is null || user.RefreshToken != request.RefreshToken || user.ExpiryDate < DateTime.UtcNow)
                return new("Invalid refresh token", null, HttpStatusCode.BadRequest);

            // ✅ Yeni tokenlər yaradılır
            var newAccessToken = await GenerateTokensAsync(user);
            return new("Token refreshed", newAccessToken, HttpStatusCode.OK);
        }
      

    }
}
