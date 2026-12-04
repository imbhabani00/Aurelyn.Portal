using Aurelyn.Portal.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Aurelyn.Portal.Models.PermissionViewModel
{
    public class RolesViewModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string Description { get; set; }
        public int RoleLevel { get; set; }
        public bool IsSystemRole { get; set; }
        public bool IsActive { get; set; }
        public int PermissionCount { get; set; }
        public int UserCount { get; set; }
        public bool CanEdit { get; set; }
    }

    public class RolesViewModelList
    {
        public List<RolesViewModel> Roles { get; set; }
        public int TotalCount { get; set; }
        public Pager Pager { get; set; }
    }

    public class RolesCreateViewModel {
        public int? RoleId { get; set; }
        [Required(ErrorMessage ="Role name is required")]
        public string? RoleName { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string? Description { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Role Type")]
        public int? RoleTypeId { get; set; }
    }
}