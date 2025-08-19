using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Enums
{
    public enum CardStatus
    {
        Pending,   // Sifariş edilib, təsdiq gözləyir
        Approved,  // Admin/mod təsdiqləyib → istifadəçi işlədə bilər
        Rejected   // Admin/mod imtina edib
    }
}
