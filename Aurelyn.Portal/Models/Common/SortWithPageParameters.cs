namespace Aurelyn.Portal.Models.Common
{
    #region SortWithPageParameters
    public class SortWithPageParameters
    {
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SearchString { get; set; }
        public string? SortParameter { get; set; }
        public string? SortDirection { get; set; }
    }
    #endregion

    #region RoleSortWithPageParameters
    public class RoleSortWithPageParameters : SortWithPageParameters
    {
        public bool? IsActive { get; set; }
    }
    #endregion

    #region UserSortWithPageParameters
    public class UserSortWithPageParameters : SortWithPageParameters
    {
        public bool? IsActive { get; set; }
    }
    #endregion

    #region PatientSortWithPageParameters
    public class PatientSortWithPageParameters : SortWithPageParameters
    {
        public bool? IsActive { get; set; }
    }
    #endregion

    #region DoctorSortWithPageParameters
    public class DoctorSortWithPageParameters : SortWithPageParameters
    {
        public bool? IsActive { get; set; }
    }
    #endregion

    #region AppointmentSortWithPageParameters
    public class AppointmentSortWithPageParameters : SortWithPageParameters
    {
        public bool? IsActive { get; set; }
    }
    #endregion
}