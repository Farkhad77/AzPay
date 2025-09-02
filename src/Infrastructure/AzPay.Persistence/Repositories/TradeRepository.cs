using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class TradeRepository : Repository<Domain.Entities.Trade>, Application.Abstracts.Repositories.ITradeRepository
    {
        public TradeRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
