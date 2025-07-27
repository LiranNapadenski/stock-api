using System;
using api.Dtos.Stock;
using api.Models;

namespace api.Interface
{

    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync();

        Task<Stock?> GetByIdAsync(int Id);

        Task<Stock> CreateAsync(Stock stockModel);

        Task<Stock?> UpdateByIdAsync(int Id, UpdateStockDto stockDto);

        Task<Stock?> DeleteByIdAsync(int Id);

        Task<bool> CheckExistsById(int id);

    }

}