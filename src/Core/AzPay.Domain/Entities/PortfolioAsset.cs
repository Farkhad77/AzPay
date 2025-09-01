using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class PortfolioAsset:BaseEntity
    {
   
        public string UserId { get; set; }
        public User User { get; set; }

        public Guid AssetId { get; set; }
        public Asset Asset { get; set; }

        public decimal Quantity { get; set; }       // Toplam miqdar
        public decimal AveragePrice { get; set; }   // Orta alış qiyməti
    }
}
