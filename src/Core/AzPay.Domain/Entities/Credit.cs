using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class Credit : BaseEntity
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public DateTime IssuedAtUtc { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PayableAmount { get; set; }
        public DateTime? LastInterestAppliedDate { get; set; }
        public DateTime DueDate { get; set; }  
        public User User { get; set; }

    }
}
