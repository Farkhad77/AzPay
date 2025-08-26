using AzPay.Application.Abstracts.Services;
using AzPay.Persistence.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence
{
    public static class ServiceRegistration
    {
        public static void RegisterService(this IServiceCollection services)
        {
            #region Repostories
            services.AddScoped<Application.Abstracts.Repositories.ITransactionRepository, Repositories.TransactionRepository>();
            services.AddScoped<Application.Abstracts.Repositories.ICardRepository, Repositories.CardRepository>();
            services.AddScoped<Application.Abstracts.Repositories.IBankAccountRepository, Repositories.BankAccountRepository>();
            #endregion
            #region Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IBankAccountService, BankAccountService>();
            services.AddScoped<ICardService, CardService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IOtpService, OtpService>();
            #endregion
        }

    }
}
