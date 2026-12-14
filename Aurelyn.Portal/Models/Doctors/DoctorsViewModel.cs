using Aurelyn.Portal.Models.Common;

namespace Aurelyn.Portal.Models.Doctors
{
    #region DoctorsSaveRequest
    public class DoctorsSaveRequest
    {
    }
    #endregion

    #region DoctorsViewModel
    public class DoctorsViewModel
    {
    }

    public class DoctorsViewModelList
    {
        public List<DoctorsViewModel> Doctors { get; set; } 
        public int TotalCount { get; set; }
        public Pager Pager { get; set; }
    }
    #endregion
}