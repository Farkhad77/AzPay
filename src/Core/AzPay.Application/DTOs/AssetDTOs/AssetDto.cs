using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.AssetDTOs
{
    public record class AssetDto
    {
        public Guid Id { get; set; }
        public string Symbol { get; set; }     // Məs: BTC, ETH
        public string Name { get; set; }       // Məs: Bitcoin, Ethereum
    }
}
