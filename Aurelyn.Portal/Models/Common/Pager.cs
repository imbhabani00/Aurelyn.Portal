namespace Aurelyn.Portal.Models.Common
{
    public class Pager
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
        public int StartItem => TotalCount == 0 ? 0 : ((PageNumber - 1) * PageSize) + 1;
        public int EndItem => Math.Min(PageNumber * PageSize, TotalCount);

        public Pager() { }
        public Pager(int? pageNumber, int? pageSize, int totalCount)
        {
            PageNumber = pageNumber is null or < 1 ? 1 : pageNumber.Value;
            PageSize = pageSize is null or < 1 ? 10 : pageSize.Value;
            TotalCount = totalCount;
        }
    }
}