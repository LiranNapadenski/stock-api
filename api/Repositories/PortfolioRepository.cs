using System;
using api.Data;
using api.Interface;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{

    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _contex;

        public PortfolioRepository(ApplicationDBContext contex)
        {
            _contex = contex;
        }

        public async Task<Portfolio> CreateAsync(Portfolio portfolio)
        {
            await _contex.Portfolios.AddAsync(portfolio);
            await _contex.SaveChangesAsync();
            return portfolio;
        }

        public async Task<Portfolio> DeleteAsync(AppUser appUser, string symbol)
        {
            var PortfolioModel = await _contex.Portfolios.FirstOrDefaultAsync(x => x.AppUserId == appUser.Id && x.Stock.Sbymbol == symbol);
            if (PortfolioModel == null)
            {
                return null;
            }

            _contex.Portfolios.Remove(PortfolioModel);
            await _contex.SaveChangesAsync();
            return PortfolioModel;
        }

        public async Task<List<Stock>> GetUserPortfolio(AppUser user)
        {
            return await _contex.Portfolios.Where(p => p.AppUserId == user.Id).Select(Portfolio => new Stock
            {
                Id = Portfolio.StockId,
                Sbymbol = Portfolio.Stock.Sbymbol,
                CompanyName = Portfolio.Stock.CompanyName,
                Purchase = Portfolio.Stock.Purchase,
                LastDiv = Portfolio.Stock.LastDiv,
                Indusrty = Portfolio.Stock.Indusrty,
                MarketCap = Portfolio.Stock.MarketCap

            }).ToListAsync();
        }
    }

}