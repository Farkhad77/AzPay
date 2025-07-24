using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class CardRepository : Repository<Domain.Entities.Card>, Application.Abstracts.Repositories.ICardRepository
    {
        public CardRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
