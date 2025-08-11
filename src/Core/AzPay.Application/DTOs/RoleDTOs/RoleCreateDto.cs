using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.RoleDTOs
{

    public record class RoleCreateDto
    {
        public string Name { get; set; } = null!;
        public List<string> PermissionsList { get; set; }
    }
}
