using AzPay.Application.DTOs.PortfolioAssetDto;
using AzPay.Application.Shared;
using AzPay.Application.Validations.PortfolioAssetValidations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IPortfolioAssetService
    {
        Task<BaseResponse<PagedResponse<PortfolioAssetDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<PortfolioAssetDto>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<PortfolioAssetDto>>> GetByUserIdAsync(string userId);
        Task<BaseResponse<List<PortfolioAssetDto>>> GetMyPortfolioAsync(string userId);
     }
}
