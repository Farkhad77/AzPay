using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class DepositAccount : BaseEntity
    {
        public string UserId { get; set; }
        public decimal Principal { get; set; }       
        public decimal InterestRate { get; set; } 
        public DepositTerm Term { get; set; }          
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsClosed { get; set; } = false;  
        public decimal ExpectedInterest { get; set; }
    }

}
