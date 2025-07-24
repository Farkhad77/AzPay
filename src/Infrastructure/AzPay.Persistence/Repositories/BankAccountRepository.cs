using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class BankAccountRepository : Repository<Domain.Entities.BankAccount>, Application.Abstracts.Repositories.IBankAccountRepository
    {
        public BankAccountRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
