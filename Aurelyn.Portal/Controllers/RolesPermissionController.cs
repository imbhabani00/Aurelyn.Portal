using Aurelyn.App.Attributes;
using Aurelyn.Portal.Constants;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.PermissionViewModel;
using Aurelyn.Portal.Service.RolesPermissions;
using Microsoft.AspNetCore.Mvc;

namespace Aurelyn.App.Controllers
{
    public class RolesPermissionController : BaseController
    {
        #region Properties
        private readonly IRolesPermissionService _rolesPermissionService;
        private readonly ILogger<RolesPermissionController> _logger;
        #endregion

        #region Constructor
        public RolesPermissionController(
            IRolesPermissionService rolesPermissionService,
            ILogger<RolesPermissionController> logger)
        {
            _rolesPermissionService = rolesPermissionService;
            _logger = logger;
        }
        #endregion

        #region Index
        [HttpGet]
        [HasPermission(PermissionConstants.RolesPermissions.View)]
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region GetRolesPermissions GET
        [HttpGet]
        [HasPermission(PermissionConstants.RolesPermissions.View)]
        public async Task<IActionResult> GetRolesPermissions(RoleSortWithPageParameters parameters)
        {
            var roles = new RolesPermissionsViewModelList();
            try
            {
                roles = await _rolesPermissionService.GetRolesPermissionsAsync(parameters);

                if (roles == null) 
                {
                    _logger.LogWarning("Roles and permissions not found for current user.");
                    return NotFound("User roles and permissions not found.");
                }

                return PartialView("_RolesList", roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.GetRolesPermissions error");
                return StatusCode(500, "Unable to load roles and permissions.");
            }
        }
        #endregion

        //#region GetPermissionMatrix GET (shield = editable, eye = readOnly)
        //[HttpGet]
        //public async Task<IActionResult> GetPermissionMatrix(int roleId, bool readOnly = false)
        //{
        //    try
        //    {
        //        var matrix = await _rolesPermissionService.GetPermissionMatrixAsync(roleId);

        //        if (matrix == null)
        //        {
        //            _logger.LogWarning("Permission matrix not found for role {RoleId}.", roleId);
        //            return NotFound("Role not found.");
        //        }

        //        matrix.ReadOnly = readOnly || !matrix.Role.CanEdit;
        //        return PartialView("_PermissionMatrix", matrix);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "RolesPermissionController.GetPermissionMatrix error");
        //        return StatusCode(500, "Unable to load permissions.");
        //    }
        //}
        //#endregion

        //#region SaveRole POST (create / edit)
        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> SaveRole(RoleSaveRequest model)
        //{
        //    var apiResponse = new ApiResponse();

        //    if (!ModelState.IsValid)
        //        return InvalidInput();

        //    try
        //    {
        //        apiResponse = await _rolesPermissionService.SaveRoleAsync(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "RolesPermissionController.SaveRole error");
        //        apiResponse.Status = false;
        //        apiResponse.Message = "An error occurred. Please try again.";
        //    }

        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region SavePermissions POST (ids of every ticked box)
        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> SavePermissions(int roleId, List<int> permissionIds)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        apiResponse = await _rolesPermissionService.SaveRolePermissionsAsync(roleId, permissionIds ?? new List<int>());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "RolesPermissionController.SavePermissions error");
        //        apiResponse.Status = false;
        //        apiResponse.Message = "An error occurred. Please try again.";
        //    }

        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region SetStatus POST (Active / Inactive)
        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> SetStatus(int roleId, bool isActive)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        apiResponse = await _rolesPermissionService.SetRoleStatusAsync(roleId, isActive);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "RolesPermissionController.SetStatus error");
        //        apiResponse.Status = false;
        //        apiResponse.Message = "An error occurred. Please try again.";
        //    }

        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region DeleteRole POST
        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteRole(int roleId)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        apiResponse = await _rolesPermissionService.DeleteRoleAsync(roleId);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "RolesPermissionController.DeleteRole error");
        //        apiResponse.Status = false;
        //        apiResponse.Message = "An error occurred. Please try again.";
        //    }

        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region Helpers
        //private ObjectResult InvalidInput()
        //{
        //    var message = ModelState.Values
        //        .SelectMany(v => v.Errors)
        //        .Select(e => e.ErrorMessage)
        //        .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? "Invalid input";

        //    return new ObjectResult(new ApiResponse { Status = false, Message = message });
        //}
        //#endregion
    }
}