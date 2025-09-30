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
        Task<BaseResponse<PagedResponse<UserDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<UserDto>> GetByIdAsync(string id);
        Task<BaseResponse<string>> DeleteAsync(string id);
    }
}
