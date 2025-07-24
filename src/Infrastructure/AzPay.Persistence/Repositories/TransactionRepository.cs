using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class TransactionRepository : Repository<Domain.Entities.Transaction>, Application.Abstracts.Repositories.ITransactionRepository
    {
        public TransactionRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
