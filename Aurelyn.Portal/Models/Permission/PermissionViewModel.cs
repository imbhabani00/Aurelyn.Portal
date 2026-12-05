using Aurelyn.Portal.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Aurelyn.Portal.Models.PermissionViewModel
{
    #region RolesViewModel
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
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Role Type")]
        public int? RoleTypeId { get; set; }
    }

    public class RolesViewModelList
    {
        public List<RolesViewModel> Roles { get; set; }
        public int TotalCount { get; set; }
        public Pager Pager { get; set; }
    }

    public class RolesCreateViewModel
    {
        public int? RoleId { get; set; }
        [Required(ErrorMessage = "Role name is required")]
        public string? RoleName { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string? Description { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Role Type")]
        public int? RoleTypeId { get; set; }
        public string? PermissionIds { get; set; }
    }
    #endregion

    #region RoleMatrix
    public class RoleMatrixHeaderViewModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = "";
        public string RoleCode { get; set; } = "";
        public string? Description { get; set; }
        public int RoleLevel { get; set; }
        public bool IsSystemRole { get; set; }
        public bool CanEdit { get; set; }
    }

    public class PermissionRowViewModel
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = "";
        public string ModuleCode { get; set; } = "";
        public int DisplayOrder { get; set; }
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = "";
        public string PermissionCode { get; set; } = "";
        public string? ActionCode { get; set; }
        public bool IsStandard { get; set; }
        public bool IsAllowed { get; set; }
        public bool CanGrant { get; set; }
    }

    public class RoleMatrixViewModel
    {
        public RoleMatrixHeaderViewModel Role { get; set; } = new();
        public List<PermissionRowViewModel> Permissions { get; set; } = new();
    }

    public class PermissionsRequest
    {
        public int RoleId { get; set; }
        public string? PermissionIds { get; set; }
    }
    #endregion
}