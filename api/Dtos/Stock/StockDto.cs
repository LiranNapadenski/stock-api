using System;
using api.Dtos.Commemt;

namespace api.Dtos.Stock
{

    public class StockDto
    {
        public int Id { get; set; }

        public string Sbymbol { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public decimal Purchase { get; set; }

        public decimal LastDiv { get; set; }

        public string Indusrty { get; set; } = string.Empty;

        public long MarketCap { get; set; }

        public List<SendCommentDto>? Comments { get; set; }
    }

}
