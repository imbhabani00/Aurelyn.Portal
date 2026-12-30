namespace Aurelyn.Portal.Models.LookUp
{
    public class LookUpViewModel {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? LocationType { get; set; }
        public int? ParentLocationId { get; set; }
    }

    public class LookUpListViewModel
    {
        public List<LookUpViewModel> LookUps { get; set; }
        public int? ReturnValue { get; set; }
    }
}