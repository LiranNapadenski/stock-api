using System;

namespace api.Dtos.Commemt
{

    public class SendCommentDto
    {

        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CeatedOn { get; set; } = DateTime.Now;

        public int? StockId { get; set; }

        public string createdBy { get; set; } = string.Empty;
    }

}