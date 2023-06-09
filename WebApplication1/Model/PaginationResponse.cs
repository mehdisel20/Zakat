namespace Coopzakat.Model
{
    public class PaginationResponse
    {
        public int PageNumber { get; private set; } = 0;

        public int PageSize { get; private set; } = 10;

        public int TotalRecords { get; set; }
        public double SoldeTotal { get; set; }

        public PaginationResponse(int pageNumber, int pageSize, int totalRecords, double soldeTotal)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            SoldeTotal = soldeTotal;
        }
    }
}
