using Aurelyn.App.Controllers;
using Aurelyn.Portal.Models.Appointments;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.Patients;
using Aurelyn.Portal.Service.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace Aurelyn.Portal.Controllers
{
    public class AppointmentsController : BaseController
    {

        #region Properties
        private readonly IAppointmentsService _appointmentsService;
        private readonly ILogger<AppointmentsController> _logger;
        #endregion

        #region Constructor
        public AppointmentsController(
            IAppointmentsService appointmentsService,
            ILogger<AppointmentsController> logger)
        {
            _appointmentsService = appointmentsService;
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
        public async Task<IActionResult> List(AppointmentSortWithPageParameters appointmentSortWithPageParameters)
        {
            var data = new AppointmentsViewModelList();
            try
            {
                data = await _appointmentsService.GetAppointmentsAsync(appointmentSortWithPageParameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AppointmentsController.List error");
            }
            return PartialView("_List", data);
        }
        #endregion
    }
}
