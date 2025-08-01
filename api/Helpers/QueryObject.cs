using System;

namespace api.Helpers
{

    public class QueryObject
    {

        public String? Symbol { get; set; } = null;

        public String? CompanyName { get; set; } = null;

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }

}