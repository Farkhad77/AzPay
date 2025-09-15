using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class Asset: BaseEntity
    {
       
        public string Symbol { get; set; }   
        public string Name { get; set; }     
        public string Type { get; set; }     
    }
}
