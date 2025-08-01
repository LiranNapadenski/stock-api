using System;
using api.Extenstions;
using api.Interface;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{

    [Route("api/portfolio")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepo;

        private readonly IPortfolioRepository _protfolioReop;

        public PortfolioController(UserManager<AppUser> userManager, IStockRepository stockRepo, IPortfolioRepository protfolioReop)
        {

            _userManager = userManager;
            _stockRepo = stockRepo;
            _protfolioReop = protfolioReop;

        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPortfolio()
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            if (appUser == null)
            {
                return StatusCode(500, "user does not exists");
            }
            var userProtfolio = await _protfolioReop.GetUserPortfolio(appUser);
            return Ok(userProtfolio);

        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddPortfolio(string Sbymbol)
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            var stockModel = await _stockRepo.GetBySymbolAsync(Sbymbol);

            if (stockModel == null)
            {
                return BadRequest($"stock with the symbol {Sbymbol} wasnt found");
            }

            var userPortfolio = await _protfolioReop.GetUserPortfolio(appUser);
            if (userPortfolio.Any(s => s.Sbymbol == Sbymbol))
            {
                return BadRequest($"stock with the symbol {Sbymbol} is alredy present");
            }

            var newPortfolio = new Portfolio
            {
                StockId = stockModel.Id,
                AppUserId = appUser.Id
            };

            newPortfolio = await _protfolioReop.CreateAsync(newPortfolio);

            if (newPortfolio == null)
            {
                return StatusCode(500, "could not create");
            }

            return Ok(stockModel.ToStockDto());


        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeleteProtfolio(string symbol)
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);

            var userPortfolio = await _protfolioReop.GetUserPortfolio(appUser);

            var filterdStock = userPortfolio.Where(s => s.Sbymbol == symbol);

            if (filterdStock.Count() == 1)
            {
                await _protfolioReop.DeleteAsync(appUser, symbol);
                return Ok();
            }
            return BadRequest("stock not found");
        }

    }

}