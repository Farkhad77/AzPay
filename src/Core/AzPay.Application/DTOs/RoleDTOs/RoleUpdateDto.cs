using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.RoleDTOs
{
    public record  class RoleUpdateDto
    {
        public string RoleId { get; set; } = null!;
        public List<string> Permissions { get; set; } = new();
    }
}
