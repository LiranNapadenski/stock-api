using System;
using api.Models;

namespace api.Interface
{

    public interface IPortfolioRepository
    {

        Task<List<Stock>> GetUserPortfolio(AppUser user);

        Task<Portfolio> CreateAsync(Portfolio portfolio);

        Task<Portfolio> DeleteAsync(AppUser appuser, string symbol);

    }

}