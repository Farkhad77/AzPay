using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.TradeDTOs;
using AzPay.Domain.Entities;
using AzPay.Domain.Enums;
using AzPay.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class TradeService:ITradeService
    {
        private readonly AzPayDbContext _context;
        private readonly IPriceService _priceService;

        public TradeService(AzPayDbContext context, IPriceService priceService)
        {
            _context = context;
            _priceService = priceService;
        }
        public Task<bool> BuyAsync(string userId, TradeDto dto)
        {
            return BuyAsyncInternal(userId, dto.Symbol, dto.Quantity);
        }

        // Private method əvvəlki BuyAsync logic-i saxlayır
        private async Task<bool> BuyAsyncInternal(string userId, string symbol, decimal quantity)
        {
            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Symbol == symbol);
            if (asset == null) return false;

            var price = await _priceService.GetPriceAsync(symbol);

            var trade = new Trade
            {
                UserId = userId,
                AssetId = asset.Id,
                Quantity = quantity,
                Price = price,
                TradeDate = DateTime.UtcNow,
                Type = TradeType.Buy
            };
            _context.Trades.Add(trade);

            var portfolio = await _context.PortfolioAssets
                .FirstOrDefaultAsync(p => p.UserId == userId && p.AssetId == asset.Id);

            if (portfolio == null)
            {
                portfolio = new PortfolioAsset
                {
                    UserId = userId,
                    AssetId = asset.Id,
                    Quantity = quantity,
                    AveragePrice = price
                };
                _context.PortfolioAssets.Add(portfolio);
            }
            else
            {
                var totalCost = portfolio.AveragePrice * portfolio.Quantity + price * quantity;
                var totalQuantity = portfolio.Quantity + quantity;
                portfolio.AveragePrice = totalCost / totalQuantity;
                portfolio.Quantity = totalQuantity;
                _context.PortfolioAssets.Update(portfolio);
            }

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> SellAsync(string userId, string symbol, decimal quantity)
   {
    var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Symbol == symbol);
    if (asset == null) return false;

    var portfolio = await _context.PortfolioAssets
        .FirstOrDefaultAsync(p => p.UserId == userId && p.AssetId == asset.Id);

    if (portfolio == null || portfolio.Quantity < quantity)
        return false; // kifayət qədər aktiv yoxdur

    var price = await _priceService.GetPriceAsync(symbol);

    var trade = new Trade
    {
        UserId = userId,
        AssetId = asset.Id,
        Quantity = quantity,
        Price = price,
        TradeDate = DateTime.UtcNow,
        Type = TradeType.Sell
    };
    _context.Trades.Add(trade);

    // Portfolio update
    portfolio.Quantity -= quantity;
    if (portfolio.Quantity == 0)
        _context.PortfolioAssets.Remove(portfolio);
    else
        _context.PortfolioAssets.Update(portfolio);

    await _context.SaveChangesAsync();
    return true;
}
    }
}
