using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Stock
{
    public class UpdateStockRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage = "Symbol can't be over 10 characters")]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        [MaxLength(100, ErrorMessage = "Company Name can't be over 100 characters")]
        public string CompanyName { get; set; } = string.Empty;
        [Required]
        [Range(1, 10000000000, ErrorMessage = "Purchase must be between 1 and 1,000,000,000")]
        public decimal Purchase { get; set; }
        [Required]
        [Range(0.001, 100, ErrorMessage = "Last Dividend must be between 0.001 and 100")]
        public decimal LastDiv { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Industry can't be over 50 characters")]
        public string Industry { get; set; } = string.Empty;
        [Required]
        [Range(1000, 1000000000000, ErrorMessage = "Market Cap must be between 1,000 and 1,000,000,000,000")]
        public long MarketCap { get; set; }
    }
}