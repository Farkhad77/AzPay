using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Contexts
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    
        public class AzPayDbContextFactory : IDesignTimeDbContextFactory<AzPayDbContext>
        {
            public AzPayDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<AzPayDbContext>();

                // appsettings.json-a bağlı qalmamaq üçün connection stringi burada əl ilə yaz
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=AzPay2;Trusted_Connection=True;TrustServerCertificate=True;");

                return new AzPayDbContext(optionsBuilder.Options);
            }
        }
    }

