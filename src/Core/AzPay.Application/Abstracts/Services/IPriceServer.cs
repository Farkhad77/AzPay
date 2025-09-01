using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IPriceService
    {
        Task<decimal> GetPriceAsync(string symbol);
    }
}
