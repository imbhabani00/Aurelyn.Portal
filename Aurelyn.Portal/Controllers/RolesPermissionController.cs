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
        //[HasPermission(PermissionConstants.RolesPermissions.View)]
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region GetRoles
        [HttpGet]
        //[HasPermission(PermissionConstants.RolesPermissions.View)]
        public async Task<IActionResult> GetRoles(RoleSortWithPageParameters parameters)
        {
            var roles = new RolesViewModelList();
            try
            {
                roles = await _rolesPermissionService.GetRolesAsync(parameters);

                if (roles == null)
                {
                    _logger.LogWarning("Roles not found for current user.");
                    return NotFound("User roles not found.");
                }
                return PartialView("_List", roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.GetRolesPermissions error");
                return StatusCode(500, "Unable to load roles and permissions.");
            }
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult LoadCreateConfirm()
        {
            var model = new RolesCreateViewModel();
            return PartialView("_Create", model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(RolesCreateViewModel rolesCreateViewModel)
        {
            var apiResponse = new ApiResponse();
            try
            {
                apiResponse = await _rolesPermissionService.CreateAsync(rolesCreateViewModel);
                if (apiResponse == null)
                {
                    apiResponse = new ApiResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.Roles save error");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region Update
        public async Task<IActionResult> LoadUpdateConfirm(int roleId)
        {
            var model = new RolesViewModel();
            model = await _rolesPermissionService.GetByIdAsync(roleId);
            return PartialView("_Update", model);
        }

        public async Task<IActionResult> Update(RolesCreateViewModel rolesCreateViewModel)
        {
            var apiResponse = new ApiResponse();
            try
            {
                apiResponse = await _rolesPermissionService.CreateAsync(rolesCreateViewModel);
                if (apiResponse == null)
                {
                    apiResponse = new ApiResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.Roles update error");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region ActiveInactiveConfirm
        [HttpGet]
        public async Task<IActionResult> LoadActiveInactiveConfirm(int roleId)
        {
            var model = new RolesViewModel();
            model = await _rolesPermissionService.GetByIdAsync(roleId);
            return PartialView("_ActiveInactive", model);
        }
        [HttpPost]
        public async Task<IActionResult> ActiveInactive(int roleId, bool isActive)
        {
            var apiResponse = new ApiResponse();
            try
            {
                apiResponse = await _rolesPermissionService.RoleActiveInactiveAsync(roleId, isActive);
                if (apiResponse == null)
                {
                    apiResponse = new ApiResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.Roles active/inactive error");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region DeleteConfirm
        [HttpGet]
        public async Task<IActionResult> LoadDeleteConfirm(int roleId)
        {
            var model = new RolesViewModel();
            model = await _rolesPermissionService.GetByIdAsync(roleId);
            return PartialView("_Delete", model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int roleId)
        {
            var apiResponse = new ApiResponse();
            try
            {
                apiResponse = await _rolesPermissionService.RoleDeleteAsync(roleId);
                if (apiResponse == null)
                {
                    apiResponse = new ApiResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.Roles delete error");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region PermissionMatrix
        [HttpGet]
        public async Task<IActionResult> PermissionMatrix(int roleId)
        {
            var model = new RoleMatrixViewModel();
            model = await _rolesPermissionService.PermissionMatrixAsync(roleId);
            return PartialView("_PermissionMatrix", model);
        }
        #endregion

        #region PermissionsSave
        [HttpPost]
        public async Task<IActionResult> PermissionsSave(PermissionsRequest permissionsRequest)
        {
            var apiResponse = new ApiResponse();
            try
            {
                apiResponse = await _rolesPermissionService.PermissionsSaveAsync(permissionsRequest);
                if (apiResponse == null)
                {
                    apiResponse = new ApiResponse();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesPermissionController.Permissions save error");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion
    }
}