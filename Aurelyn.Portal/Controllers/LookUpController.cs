using Aurelyn.App.Controllers;
using Aurelyn.Portal.Models.LookUp;
using Aurelyn.Portal.Service.LookUp;
using Microsoft.AspNetCore.Mvc;

namespace Aurelyn.Portal.Controllers
{
    public class LookUpController : BaseController
    {
        #region Properties
        private readonly ILogger<LookUpController> _logger;
        private readonly ILookUpService _lookUpService;
        #endregion

        #region Constructor
        public LookUpController(ILogger<LookUpController> logger, ILookUpService lookUpService)
        {
            _logger = logger;
            _lookUpService = lookUpService;
        }
        #endregion

        #region GetRoles
        public async Task<IActionResult> GetRoles(bool forUserCreate)
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetRolesAsync(forUserCreate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetRoles error");
            }
            return new ObjectResult(result);
        }
        #endregion

        #region GetRolesTypes
        public async Task<IActionResult> GetRolesTypes()
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetRolesTypesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetRolesTypes error");
            }
            return new ObjectResult(result);
        }
        #endregion

        #region GetDepartments
        public async Task<IActionResult> GetDepartments()
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetDepartmentsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetDepartments error");
            }
            return new ObjectResult(result);
        }
        #endregion

        #region GetGenders
        public async Task<IActionResult> GetGenders()
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetGendersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetGenders error");
            }
            return new ObjectResult(result);
        }
        #endregion

        #region GetMaritalStatus
        public async Task<IActionResult> GetMaritalStatus()
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetMaritalStatusAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetMaritalStatus error");
            }
            return new ObjectResult(result);
        }
        #endregion

        #region GetBloodGroups
        public async Task<IActionResult> GetBloodGroups()
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetBloodGroupsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetBloodGroups error");
            }
            return new ObjectResult(result);
        }
        #endregion

        #region GetLocations

        public async Task<IActionResult> GetLocations()
        {
            var result = new LookUpListViewModel();

            try
            {
                result = await _lookUpService.GetLocationsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LookUpController.GetLocations error");
            }

            return new ObjectResult(result);
        }

        #endregion
    }
}