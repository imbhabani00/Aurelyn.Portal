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
        public LookUpController(ILogger<LookUpController> logger , ILookUpService lookUpService)
        {
            _logger = logger;
            _lookUpService = lookUpService;
        }
        #endregion

        #region GetRoles
        public async Task<IActionResult> GetRoles()
        {
            var result = new LookUpListViewModel();
            try
            {
                result = await _lookUpService.GetRolesAsync();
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
    }
}