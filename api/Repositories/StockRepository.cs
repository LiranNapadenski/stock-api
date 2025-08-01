using System;
using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Interface;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;
        public StockRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stocks = _context.Stocks.Include(c => c.Comments).ThenInclude(a => a.AppUser).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                stocks = stocks.Where(s => s.CompanyName.Contains(query.CompanyName));
            }

            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocks = stocks.Where(s => s.Sbymbol.Contains(query.Symbol));
            }

            var SkipNumber = (query.PageNumber - 1) * query.PageSize;

            return await stocks.Skip(SkipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int Id)
        {
            return await _context.Stocks.Include(c => c.Comments).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(x => x.Id == Id);
        }
        public async Task<Stock> CreateAsync(Stock stockModel)
        {
            await _context.Stocks.AddAsync(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

        public async Task<Stock?> UpdateByIdAsync(int Id, UpdateStockDto stockDto)
        {
            var StockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == Id);

            if (StockModel == null)
            {
                return null;
            }

            StockModel.Sbymbol = stockDto.Sbymbol;
            StockModel.CompanyName = stockDto.CompanyName;
            StockModel.Purchase = stockDto.Purchase;
            StockModel.LastDiv = stockDto.LastDiv;
            StockModel.Indusrty = stockDto.Indusrty;
            StockModel.MarketCap = stockDto.MarketCap;

            await _context.SaveChangesAsync();

            return StockModel;
        }

        public async Task<Stock?> DeleteByIdAsync(int Id)
        {
            var StockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == Id);

            if (StockModel == null)
            {
                return null;
            }

            _context.Stocks.Remove(StockModel);
            await _context.SaveChangesAsync();
            return StockModel;
        }

        public async Task<bool> CheckExistsById(int id)
        {
            return await _context.Stocks.AnyAsync(s => s.Id == id);
        }

        public async Task<Stock?> GetBySymbolAsync(string Symbol)
        {
            return await _context.Stocks.FirstOrDefaultAsync(x => x.Sbymbol == Symbol);
        }
    }

}