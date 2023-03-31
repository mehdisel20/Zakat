namespace Coopzakat.Model
{
    public class PaginationFilter
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public PaginationFilter()
        {
            this.PageNumber = 0;
            this.PageSize = 10;
        }

        public PaginationFilter(int pageNumber, int pageSize)
        {
            this.PageNumber = pageNumber;
            this.PageSize = pageSize;
        }

        public PaginationFilter(int pageNumber)
        {
            this.PageNumber = pageNumber;
            this.PageSize = 10;
        }
    }
}
