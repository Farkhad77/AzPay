using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.PortfolioAssetDto;
using AzPay.Application.Shared;
using AzPay.Application.Validations.PortfolioAssetValidations;
using AzPay.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class PortfolioAssetService : IPortfolioAssetService
    {
        private readonly IRepository<PortfolioAsset> _portfolioAssetRepository;

        public PortfolioAssetService(IRepository<PortfolioAsset> portfolioAssetRepository)
        {
            _portfolioAssetRepository = portfolioAssetRepository;
        }

        public async Task<BaseResponse<PagedResponse<PortfolioAssetDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _portfolioAssetRepository.GetAll()
                .Include(p => p.Asset);

            var totalRecords = await query.CountAsync();

            var portfolioAssets = await query
                .OrderBy(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PortfolioAssetDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    AssetId = p.AssetId,
                    AssetName = p.Asset.Name,
                    Quantity = p.Quantity,
                    AveragePrice = p.AveragePrice,
                    CreatedAt = (DateTime)p.CreatedAt
                })
                .ToListAsync();

            if (!portfolioAssets.Any())
                return new BaseResponse<PagedResponse<PortfolioAssetDto>>("No portfolio assets found", HttpStatusCode.NotFound);

            var pagedResponse = new PagedResponse<PortfolioAssetDto>(portfolioAssets, totalRecords, pageNumber, pageSize);
            return new BaseResponse<PagedResponse<PortfolioAssetDto>>(pagedResponse, "Portfolio assets retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<PortfolioAssetDto>> GetByIdAsync(Guid id)
        {
            var asset = await _portfolioAssetRepository
                .GetByFiltered(p => p.Id == id)
                .Include(p => p.Asset)
                .Select(p => new PortfolioAssetDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    AssetId = p.AssetId,
                    AssetName = p.Asset.Name,
                    Quantity = p.Quantity,
                    AveragePrice = p.AveragePrice,
                    CreatedAt = (DateTime)p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (asset == null)
                return new BaseResponse<PortfolioAssetDto>("Portfolio asset not found", HttpStatusCode.NotFound);

            return new BaseResponse<PortfolioAssetDto>(asset, "Portfolio asset retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<PortfolioAssetDto>>> GetByUserIdAsync(string userId)
        {
            var assets = await _portfolioAssetRepository
                .GetByFiltered(p => p.UserId == userId)
                .Include(p => p.Asset)
                .Select(p => new PortfolioAssetDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    AssetId = p.AssetId,
                    AssetName = p.Asset.Name,
                    Quantity = p.Quantity,
                    AveragePrice = p.AveragePrice,
                    CreatedAt = (DateTime)p.CreatedAt
                })
                .ToListAsync();

            if (!assets.Any())
                return new BaseResponse<List<PortfolioAssetDto>>("No portfolio assets found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<PortfolioAssetDto>>(assets, "Portfolio assets retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<PortfolioAssetDto>>> GetMyPortfolioAsync(string userIdFromToken)
        {
            var assets = await _portfolioAssetRepository
                .GetByFiltered(p => p.UserId == userIdFromToken)
                .Include(p => p.Asset)
                .Select(p => new PortfolioAssetDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    AssetId = p.AssetId,
                    AssetName = p.Asset.Name,
                    Quantity = p.Quantity,
                    AveragePrice = p.AveragePrice,
                    CreatedAt = (DateTime)p.CreatedAt
                })
                .ToListAsync();

            if (!assets.Any())
                return new BaseResponse<List<PortfolioAssetDto>>("You have no portfolio assets", HttpStatusCode.NotFound);

            return new BaseResponse<List<PortfolioAssetDto>>(assets, "Your portfolio retrieved successfully", HttpStatusCode.OK);
        }
    }


}
