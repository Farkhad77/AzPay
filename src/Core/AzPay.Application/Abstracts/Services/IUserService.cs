using AzPay.Application.DTOs.TradeDTOs;
using AzPay.Application.DTOs.UserDTOs;
using AzPay.Application.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IUserService
    {
        Task<BaseResponse<string>> RegisterAsync(UserRegisterDto dto);
        Task<BaseResponse<TokenResponse>> Login(UserLoginDto dto);
        Task<BaseResponse<TokenResponse>> RefreshTokenAsync(RefreshTokenRequest request);
        
    }
}
