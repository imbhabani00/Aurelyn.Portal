namespace Aurelyn.Portal.Models.Common
{
    public class SortWithPageParameters
    {
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SearchString { get; set; }
        public string? SortParameter { get; set; }
        public string? SortDirection { get; set; }
    }
    public class RoleSortWithPageParameters : SortWithPageParameters
    {
        public bool? IsActive { get; set; }
    }
}
