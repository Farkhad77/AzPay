using AzPay.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Jobs
{
    public class MonthlyInterestJob
    {
        private readonly AzPayDbContext _context;

        public MonthlyInterestJob(AzPayDbContext context)
        {
            _context = context;
        }

        public async Task AddMonthlyInterestAsync()
        {
            var today = DateTime.UtcNow.Date;
            var credits = await _context.Credits.ToListAsync();

            foreach (var credit in credits)
            {
                var lastApplied = credit.LastInterestAppliedDate ?? credit.IssuedAtUtc.Date;
                int monthsPassed = ((today.Year - lastApplied.Year) * 12) + today.Month - lastApplied.Month;

                for (int i = 0; i < monthsPassed; i++)
                    credit.PayableAmount *= 1.05m;

                if (monthsPassed > 0)
                    credit.LastInterestAppliedDate = today;
            }

            await _context.SaveChangesAsync();
        }
    }
}
