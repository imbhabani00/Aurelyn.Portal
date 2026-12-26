namespace Aurelyn.Portal.Models.LookUp
{
    public class LookUpViewModel {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
    }

    public class LookUpListViewModel
    {
        public List<LookUpViewModel> LookUps { get; set; }
        public int? ReturnValue { get; set; }
    }
}