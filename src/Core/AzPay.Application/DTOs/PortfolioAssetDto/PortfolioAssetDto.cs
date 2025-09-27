using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.PortfolioAssetDto
{
    public record class PortfolioAssetDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } // Asset entity-dən
        public decimal Quantity { get; set; }
        public decimal AveragePrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
