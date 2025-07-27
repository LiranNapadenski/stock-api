using System;

namespace api.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CeatedOn { get; set; } = DateTime.UtcNow;

        public int? StockId { get; set; }
        
        public Stock? stock { get; set; }
    }
}