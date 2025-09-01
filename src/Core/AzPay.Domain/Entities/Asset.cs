using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class Asset: BaseEntity
    {
       
        public string Symbol { get; set; }   // Məs: "AAPL", "BTC"
        public string Name { get; set; }     // Məs: "Apple Inc.", "Bitcoin"
        public string Type { get; set; }     // "Stock" və ya "Crypto"
    }
}
