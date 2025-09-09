using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class DepositAccountRepository : Repository<Domain.Entities.DepositAccount>, Application.Abstracts.Repositories.IDepositAccountRepository
    {
        public DepositAccountRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
