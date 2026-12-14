using Aurelyn.Portal.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Aurelyn.Portal.Models.Patients
{
    #region PatientSaveRequest

    public class PatientSaveRequest
    {
        public int? PatientProfileId { get; set; }     

        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [StringLength(30)]
        public string? Gender { get; set; }

        [StringLength(10)]
        public string? BloodGroup { get; set; }

        [StringLength(30)]
        public string? MaritalStatus { get; set; }

        [StringLength(500)]
        public string? AddressLine1 { get; set; }

        [StringLength(500)]
        public string? AddressLine2 { get; set; }

        [StringLength(500)]
        public string? City { get; set; }

        [StringLength(500)]
        public string? State { get; set; }

        [StringLength(500)]
        public string? ZipCode { get; set; }

        [StringLength(500)]
        public string? Country { get; set; }

        [StringLength(150)]
        public string? EmergencyContactName { get; set; }

        [StringLength(20)]
        public string? EmergencyContactNumber { get; set; }

        [StringLength(50)]
        public string? EmergencyContactRelation { get; set; }
    }
    #endregion

    #region PatientsViewModel
    public class PatientsViewModel
    {
        public int PatientProfileId { get; set; }    
        public int UserId { get; set; }
        public string PatientCode { get; set; }          
        public string FullName { get; set; }               
        public int? Age { get; set; }                      
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
    }

    public class PatientsViewModelList
    {
        public List<PatientsViewModel> Patients { get; set; }
        public int TotalCount { get; set; }
        public Pager Pager { get; set; } = new Pager();
    }
    #endregion
}