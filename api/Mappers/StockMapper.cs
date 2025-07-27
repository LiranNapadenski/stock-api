using System;
using api.Dtos.Stock;
using api.Models;

namespace api.Mappers
{
    public static class StockMappers
    {
        public static StockDto ToStockDto(this Stock stockModel)
        {
            return new StockDto
            {
                Id = stockModel.Id,
                Sbymbol = stockModel.Sbymbol,
                Purchase = stockModel.Purchase,
                CompanyName = stockModel.CompanyName,
                LastDiv = stockModel.LastDiv,
                Indusrty = stockModel.Indusrty,
                MarketCap = stockModel.MarketCap,
                Comments = stockModel.Comments.Select(s => s.FromCommentToSendComment()).ToList()
            };
        }

        public static Stock ToStockFromRequestBodyStodck(this CreateStockRequestDto RequestBodyDto)
        {
            return new Stock
            {
                Sbymbol = RequestBodyDto.Sbymbol,
                Purchase = RequestBodyDto.Purchase,
                CompanyName = RequestBodyDto.CompanyName,
                LastDiv = RequestBodyDto.LastDiv,
                Indusrty = RequestBodyDto.Indusrty,
                MarketCap = RequestBodyDto.MarketCap
            };
        }
        
        public static Stock ToStockFromUpdateStockDto(this UpdateStockDto RequestBodyDto)
        {
            return new Stock
            {
                Sbymbol = RequestBodyDto.Sbymbol,
                Purchase = RequestBodyDto.Purchase,
                CompanyName = RequestBodyDto.CompanyName,
                LastDiv = RequestBodyDto.LastDiv,
                Indusrty = RequestBodyDto.Indusrty,
                MarketCap = RequestBodyDto.MarketCap
            }; 
        }
    }
}