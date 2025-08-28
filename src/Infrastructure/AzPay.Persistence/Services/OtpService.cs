using AzPay.Application.Abstracts.Services;
using AzPay.Domain.Entities;
using AzPay.Persistence.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class OtpService : IOtpService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IEmailService _emailService;
        private readonly StackExchange.Redis.IDatabase _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AzPayDbContext _context ;
        private readonly UserManager<User> _userManager;


        public OtpService(IConnectionMultiplexer redis, IEmailService emailService, IHttpContextAccessor httpContextAccessor,AzPayDbContext context, UserManager<User> userManager)
        {
            _redis = redis;
            _db = redis.GetDatabase();
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _userManager = userManager;
        }


        public async Task GenerateOtpAsync(string userId, string email)
        {
            if (string.IsNullOrEmpty(email))
                throw new Exception("User email not found.");

            var otp = new Random().Next(100000, 999999).ToString();

            // Redis-ə userId ilə yaz
            await _db.StringSetAsync($"otp:{userId}", otp, TimeSpan.FromMinutes(5));

            // Email göndər
            await _emailService.SendEmailAsync(email, "Your OTP Code", $"Your OTP code is {otp}");
        }



        public async Task<bool> VerifyOtpAsync(string userId, string otp)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.Email))
                throw new Exception("User email not found.");

            var cachedOtp = await _db.StringGetAsync($"otp:{userId}");
            if (cachedOtp.IsNullOrEmpty) return false;

            if (cachedOtp == otp)
            {
                await _db.KeyDeleteAsync($"otp:{userId}");
                return true;
            }

            return false;
        }
    }
}
