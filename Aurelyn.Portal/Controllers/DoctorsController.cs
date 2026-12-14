using Aurelyn.App.Controllers;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.Doctors;
using Aurelyn.Portal.Service.Doctors;
using Microsoft.AspNetCore.Mvc;

namespace Aurelyn.Portal.Controllers
{
    public class DoctorsController : BaseController
    {
        #region Properties
        private readonly IDoctorsService _doctorsService;
        private readonly ILogger<DoctorsController> _logger;
        #endregion

        #region Constructor
        public DoctorsController(
            IDoctorsService doctorsService,
            ILogger<DoctorsController> logger)
        {
            _doctorsService = doctorsService;
            _logger = logger;
        }
        #endregion

        #region Index 
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region List 
        public async Task<IActionResult> List(DoctorSortWithPageParameters doctorSortWithPageParameters)
        {
            var data = new DoctorsViewModelList();
            try
            {
                data = await _doctorsService.GetDoctorsAsync(doctorSortWithPageParameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DoctorsController.List error");
            }
            return PartialView("_List", data);
        }
        #endregion
    }
}
