using Aurelyn.App.Controllers;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.Patients;
using Aurelyn.Portal.Service.Patients;
using Microsoft.AspNetCore.Mvc;

namespace Aurelyn.Portal.Controllers
{
    public class PatientsController : BaseController
    {

        #region Properties
        private readonly IPatientsService _patientsService;
        private readonly ILogger<PatientsController> _logger;
        #endregion

        #region Constructor
        public PatientsController(
            IPatientsService patientsService,
            ILogger<PatientsController> logger)
        {
            _patientsService = patientsService;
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
        public async Task<IActionResult> List(PatientSortWithPageParameters patientSortWithPageParameters)
        {
            var data = new PatientsViewModelList();
            try
            {
                data = await _patientsService.GetPatientsAsync(patientSortWithPageParameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PatientsController.List error");
            }
            return PartialView("_List", data);
        }
        #endregion
    }
}