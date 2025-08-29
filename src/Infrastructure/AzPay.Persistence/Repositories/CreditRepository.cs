using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class CreditRepository : Repository<Domain.Entities.Credit>, Application.Abstracts.Repositories.ICreditRepository
    {
        public CreditRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
