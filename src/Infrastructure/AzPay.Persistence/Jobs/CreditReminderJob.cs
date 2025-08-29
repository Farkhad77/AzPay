using AzPay.Application.Abstracts.Services;
using AzPay.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Jobs
{
    public class CreditReminderJob
    {
        private readonly AzPayDbContext _context;
        private readonly IEmailService _emailService;

        public CreditReminderJob(AzPayDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task SendPaymentRemindersAsync()
        {
            var tomorrow = DateTime.UtcNow.Date.AddDays(1);

            // 1 gün qalan kredilər
            var creditsDue = await _context.Credits
                .Include(c => c.User)
                .Where(c => c.DueDate.Date == tomorrow)
                .ToListAsync();

            foreach (var credit in creditsDue)
            {
                if (string.IsNullOrEmpty(credit.User?.Email))
                    continue;

                var subject = "Credit payment reminder";
                var body = $"Dear {credit.User.FullName},\n\n" +
                           $"Your credit payment of {credit.PayableAmount:C} is due on {credit.DueDate:yyyy-MM-dd}.\n" +
                           "Please make the payment on time.\n\nThank you.";

                await _emailService.SendEmailAsync(credit.User.Email, subject, body);
            }
        }
    }

}
