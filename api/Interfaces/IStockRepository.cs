using System;
using api.Dtos.Stock;
using api.Helpers;
using api.Models;

namespace api.Interface
{

    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync(QueryObject query);

        Task<Stock?> GetByIdAsync(int Id);

        Task<Stock?> GetBySymbolAsync(string Sbymbol);

        Task<Stock> CreateAsync(Stock stockModel);

        Task<Stock?> UpdateByIdAsync(int Id, UpdateStockDto stockDto);

        Task<Stock?> DeleteByIdAsync(int Id);

        Task<bool> CheckExistsById(int id);

    }

}