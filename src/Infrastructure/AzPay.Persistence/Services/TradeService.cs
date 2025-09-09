using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.AssetDTOs;
using AzPay.Application.DTOs.TradeDTOs;
using AzPay.Application.DTOs.UserDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using AzPay.Domain.Enums;
using AzPay.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class TradeService : ITradeService
    {
        private readonly AzPayDbContext _context;
        private readonly IPriceService _priceService;
        private readonly UserManager<User> _userManager;
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<BankAccount> _bankRepository;

        public TradeService(AzPayDbContext context, IPriceService priceService, IRepository<Card> cardRepository,UserManager<User> userManager, IRepository<BankAccount> bankRepository
            )
        {
            _context = context;
            _priceService = priceService;
            _cardRepository = cardRepository;
            _userManager = userManager;
            _bankRepository = bankRepository;
        }

        public async Task<TradeResponseDto> BuyTradeAsync(string userId, TradeBuyRequestDto dto)
        {
            var user = await _context.Users
                .Include(u => u.PortfolioAssets)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found.");

            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Symbol == dto.Symbol);
            if (asset == null)
            {
                asset = new Asset
                {
                    Id = Guid.NewGuid(),
                    Symbol = dto.Symbol.ToUpperInvariant(),
                    Name = dto.Symbol.ToUpperInvariant(),
                    Type = "Stock"
                };

                _context.Assets.Add(asset);
                await _context.SaveChangesAsync();
            }

            var price = await _priceService.GetPriceAsync(dto.Symbol);

            var trade = new Trade
            {
                UserId = userId,
                AssetId = asset.Id,
                Quantity = dto.Quantity,
                Price = price,
                TradeDate = DateTime.UtcNow,
                Type = TradeType.Buy,
                Status = TradeStatus.Completed
            };

            if (user.TradeBalance < price * dto.Quantity)
            {
                trade.Status = TradeStatus.Failed;
            }
            else
            {
                // balance-dan çıxırıq
                user.TradeBalance -= price * dto.Quantity;

                // portfolio-ya əlavə edirik
                var portfolio = await _context.PortfolioAssets
                    .FirstOrDefaultAsync(p => p.UserId == user.Id && p.AssetId == asset.Id);

                if (portfolio == null)
                {
                    portfolio = new PortfolioAsset
                    {
                        UserId = user.Id,
                        AssetId = asset.Id,
                        Quantity = dto.Quantity,
                        AveragePrice = price
                    };
                    _context.PortfolioAssets.Add(portfolio);
                }
                else
                {
                    var totalValue = portfolio.AveragePrice * portfolio.Quantity + price * dto.Quantity;
                    portfolio.Quantity += dto.Quantity;
                    portfolio.AveragePrice = totalValue / portfolio.Quantity;
                    _context.PortfolioAssets.Update(portfolio);
                }
            }

            _context.Trades.Add(trade);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return new TradeResponseDto
            {
                TradeId = trade.Id,
                Symbol = dto.Symbol,
                Quantity = trade.Quantity,
                Price = trade.Price,
                TradeDate = trade.TradeDate,
                Type = trade.Type,
                ProfitLoss = trade.ProfitLoss,
                Status = trade.Status
            };
        }


        public async Task<TradeResponseDto> SellTradeAsync(string userId, TradeSellRequestDto dto)
        {
            var trade = await _context.Trades
                .Include(t => t.Asset)
                .FirstOrDefaultAsync(t => t.Id == dto.TradeId);

            if (trade == null || trade.UserId != userId)
                throw new Exception("Trade not found or not authorized.");

            if (trade.Type != TradeType.Buy || trade.Status != TradeStatus.Completed)
                throw new Exception("Only completed BUY trades can be sold.");

            var user = await _context.Users
                .Include(u => u.PortfolioAssets)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found.");

            var portfolio = user.PortfolioAssets.FirstOrDefault(p => p.AssetId == trade.AssetId);
            if (portfolio == null || portfolio.Quantity < trade.Quantity)
                throw new Exception("Not enough assets to sell.");

            var price = await _priceService.GetPriceAsync(trade.Asset.Symbol);

            var sellTrade = new Trade
            {
                UserId = userId,
                AssetId = trade.AssetId,
                Quantity = trade.Quantity,
                Price = price,
                TradeDate = DateTime.UtcNow,
                Type = TradeType.Sell,
                Status = TradeStatus.Completed,
                ProfitLoss = (price - trade.Price) * trade.Quantity
                
            };

            // portfolio-dan çıxırıq
            portfolio.Quantity -= trade.Quantity;
            if (portfolio.Quantity <= 0)
            {
                _context.PortfolioAssets.Remove(portfolio);
            }
            else
            {
                _context.PortfolioAssets.Update(portfolio);
            }

            // balance-a əlavə edirik
            user.TradeBalance += price * trade.Quantity;

            _context.Trades.Add(sellTrade);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return new TradeResponseDto
            {
                TradeId = sellTrade.Id,
                Symbol = trade.Asset.Symbol,
                Quantity = sellTrade.Quantity,
                Price = sellTrade.Price,
                TradeDate = sellTrade.TradeDate,
                Type = sellTrade.Type,
                ProfitLoss = sellTrade.ProfitLoss,
                Status = sellTrade.Status
            };
        }

        public async Task<IEnumerable<TradeResponseDto>> GetMyTradesAsync(string userId)
        {
            return await _context.Trades
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.TradeDate)
                .Select(t => new TradeResponseDto
                {
                    TradeId = t.Id,
                    Symbol = t.Asset.Symbol,
                    Quantity = t.Quantity,
                    Price = t.Price,
                    TradeDate = t.TradeDate,
                    Type = t.Type,
                    ProfitLoss = t.ProfitLoss,
                    Status = t.Status
                })
                .ToListAsync();
        }
        public async Task<bool> AddFundsFromCardAsync(string userId, AddFundsFromCardDto dto)
        {
            var user = await _context.Users
                .Include(u => ((User)u).Cards)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found.");

            if (dto.Amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            var appUser = (User)user;
            var card = appUser.Cards.FirstOrDefault(c => c.CardNumber == dto.CardNumber);
            if (card == null)
                throw new Exception("Card does not belong to the user.");

            if (card.Balance < dto.Amount)
                throw new Exception("Insufficient funds on the card.");

            // Kartdan pul çıxılır
            card.Balance -= dto.Amount;
            _cardRepository.Update(card);

            // Trade balansına əlavə olunur
            appUser.TradeBalance += dto.Amount;
            _context.Users.Update(appUser);

            await _cardRepository.SaveChangeAsync();
            return true;
        }
        public async Task<bool> AddFundsFromBankAsync(string userId, AddFundsFromBankDto dto)
        {
            var user = await _context.Users
                .Include(u => ((User)u).BankAccounts)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found.");

            if (dto.Amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            var appUser = (User)user;
            var account = appUser.BankAccounts.FirstOrDefault(b => b.IBAN == dto.IBAN);
            if (account == null)
                throw new Exception("Bank account does not belong to the user.");

            if (account.Balance < dto.Amount)
                throw new Exception("Insufficient funds on the bank account.");

            // Bank hesabından pul çıxılır
            account.Balance -= dto.Amount;
            _bankRepository.Update(account);

            // Trade balansına əlavə olunur
            appUser.TradeBalance += dto.Amount;
            _context.Users.Update(appUser);

            await _bankRepository.SaveChangeAsync();
            return true;
        }
        public async Task<BaseResponse<bool>> DeleteTradeAsync(Guid tradeId)
        {
            var trade = await _context.Trades.FirstOrDefaultAsync(t => t.Id == tradeId);

            if (trade == null)
                return new BaseResponse<bool>("Trade tapılmadı", HttpStatusCode.NotFound);

            _context.Trades.Remove(trade);
            await _context.SaveChangesAsync();

            return new BaseResponse<bool>(true, "Trade uğurla silindi", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<TradeDto>> GetByIdAsync(Guid tradeId)
        {
            var trade = await _context.Trades
                .Include(t => t.User)
                .Include(t => t.Asset)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == tradeId);

            if (trade == null)
                return new BaseResponse<TradeDto>("Trade tapılmadı", HttpStatusCode.NotFound);

            var dto = new TradeDto
            {
                UserId = trade.UserId,
                User = new UserDto
                {
                    Id = trade.User.Id,
                    FullName = trade.User.FullName,
                    Email = trade.User.Email
                },
                AssetId = trade.AssetId,
                Asset = new AssetDto
                {
                    Id = trade.Asset.Id,
                    Symbol = trade.Asset.Symbol,
                    Name = trade.Asset.Name
                },
                Quantity = trade.Quantity,
                Price = trade.Price,
                TradeDate = trade.TradeDate,
                Type = trade.Type,
                ProfitLoss = trade.ProfitLoss,
                Status = trade.Status
            };

            return new BaseResponse<TradeDto>(dto, "Trade məlumatı uğurla gətirildi", HttpStatusCode.OK);
        }


        public async Task<BaseResponse<List<TradeDto>>> GetAllAsync()
        {
            var trades = await _context.Trades
                .Include(t => t.User)
                .Include(t => t.Asset)
                .AsNoTracking()
                .Select(trade => new TradeDto
                {
                    UserId = trade.UserId,
                    User = new UserDto
                    {
                        Id = trade.User.Id,
                        FullName = trade.User.FullName,
                        Email = trade.User.Email
                    },
                    AssetId = trade.AssetId,
                    Asset = new AssetDto
                    {
                        Id = trade.Asset.Id,
                        Symbol = trade.Asset.Symbol,
                        Name = trade.Asset.Name
                    },
                    Quantity = trade.Quantity,
                    Price = trade.Price,
                    TradeDate = trade.TradeDate,
                    Type = trade.Type,
                    ProfitLoss = trade.ProfitLoss,
                    Status = trade.Status
                })
                .ToListAsync();

            return new BaseResponse<List<TradeDto>>(trades, "Trade siyahısı uğurla gətirildi", HttpStatusCode.OK);
        }


    }
}

