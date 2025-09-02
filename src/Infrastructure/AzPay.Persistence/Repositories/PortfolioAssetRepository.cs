using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class PortfolioAssetRepository : Repository<Domain.Entities.PortfolioAsset>, Application.Abstracts.Repositories.IPortfolioAssetRepository
    {
        public PortfolioAssetRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
