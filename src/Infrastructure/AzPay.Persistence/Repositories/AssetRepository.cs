using AzPay.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Repositories
{
    public class AssetRepository : Repository<Domain.Entities.Asset>, Application.Abstracts.Repositories.IAssetRepository
    {
        public AssetRepository(AzPayDbContext context) : base(context)
        {
        }
    }
}
