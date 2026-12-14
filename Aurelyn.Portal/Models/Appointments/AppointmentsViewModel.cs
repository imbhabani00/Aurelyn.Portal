using Aurelyn.Portal.Models.Common;

namespace Aurelyn.Portal.Models.Appointments
{
    #region AppointmentsSaveRequest
    public class AppointmentsSaveRequest
    {
    }
    #endregion

    #region AppointmentsViewModel
    public class AppointmentsViewModel
    {
    }
    public class AppointmentsViewModelList
    {
        public List<AppointmentsViewModel> Appointments { get; set; }
        public int TotalCount { get; set; }
        public Pager Pager { get; set; }
    }
    #endregion
}
