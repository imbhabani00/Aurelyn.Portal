using Aurelyn.Portal.Models.Common;

namespace Aurelyn.Portal.Models.User
{
    #region UserDetails
    public class UserDetails
    {
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string Initials { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountStatus { get; set; }
        public bool EmailVerified { get; set; }
        public bool PhoneVerified { get; set; }
        public bool IsActive { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine1 { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ProfilePictureKey { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string ProfileVerificationStatus { get; set; }
        public string? ProfileRejectionReason { get; set; }
    }
    #endregion

    #region UserProfileUpdateRequest
    public class UserProfileUpdateRequest
    {
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
    }
    #endregion

    #region UpdateProfilePictureRequest
    public class UpdateProfilePictureRequest
    {
        public string? ProfilePictureKey { get; set; }
    }
    #endregion

    #region UsersViewModel
    public class UsersViewModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public DateTime? LockedUntil { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string Initials { get; set; }
        public string ProfileVerificationStatus { get; set; }
    }

    public class UsersViewModelList
    {
        public List<UsersViewModel> Users { get; set; }
        public int TotalCount { get; set; }
        public Pager Pager { get; set; }
    }
    #endregion
}