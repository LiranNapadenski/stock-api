using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Stock
{

    public class CreateStockRequestDto
    {

        [Required]
        [MaxLength(10, ErrorMessage = "Symbol lentgh have to be less then 10")]
        public string Sbymbol { get; set; } = string.Empty;

        [Required]
        [MaxLength(10, ErrorMessage = "company name lentgh has to be less then 10")]
        public string CompanyName { get; set; } = string.Empty;


        [Required]
        [Range(1, 1E+12)]
        public decimal Purchase { get; set; }

        [Required]
        [Range(0.001, 100)]
        public decimal LastDiv { get; set; }

        [Required]
        [MaxLength(10, ErrorMessage = "Industry cannot be over 10")]
        public string Indusrty { get; set; } = string.Empty;

        [Required]
        [Range(1, 5E+12)]
        public long MarketCap { get; set; }
    }

}