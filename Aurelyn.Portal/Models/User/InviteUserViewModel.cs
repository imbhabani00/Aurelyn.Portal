using System.ComponentModel.DataAnnotations;

namespace Aurelyn.Portal.Models.User
{
    public class InviteUserViewModel
    {
        [Required(ErrorMessage = "First name is required")]
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        [Required(ErrorMessage = "Last name is required")]
        public string? LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Role is required")]
        public int? RoleId { get; set; }

        // Doctor
        [Required(ErrorMessage = "Department is required")]
        public int? DepartmentId { get; set; }
        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(300)]
        public string? Specialization { get; set; }
        [Required(ErrorMessage = "Qualification is required")]
        [StringLength(400)]
        public string? Qualification { get; set; }
        [Required(ErrorMessage = "License number is required")]
        [StringLength(200)]
        public string? LicenseNumber { get; set; }
        [Required(ErrorMessage = "Experience is required")]
        [Range(0, 70, ErrorMessage = "Experience must be 0 to 70")]
        public decimal? ExperienceYears { get; set; }
        [Required(ErrorMessage = "Consultation fee is required")]
        [Range(0, 1000000, ErrorMessage = "Enter a valid fee")]
        public decimal? ConsultationFee { get; set; }
        [Required(ErrorMessage = "Date of birth is required")]
        public DateTime? DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        public int? GenderId { get; set; }
        [Required(ErrorMessage = "Biography is required")]
        [StringLength(4000)]
        public string? Biography { get; set; }

        // Patient
        [Required(ErrorMessage = "Date of birth is required")]
        public DateTime? PatientDateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        public int? PatientGenderId { get; set; }
        [Required(ErrorMessage = "Blood group is required")]
        public int? BloodGroupId { get; set; }
        [Required(ErrorMessage = "Address is required")]
        [StringLength(1000)]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Country is required")]
        [StringLength(200)]
        public string? Country { get; set; }
        [Required(ErrorMessage = "State is required")]
        public int? StateId { get; set; }
        [Required(ErrorMessage = "District is required")]
        public int? DistrictId { get; set; }
        [Required(ErrorMessage = "City is required")]
        public int? CityId { get; set; }
        [Required(ErrorMessage = "Postal code is required")]
        [StringLength(40)]
        public string? PostalCode { get; set; }
        [Required(ErrorMessage = "Contact name is required")]
        [StringLength(300)]
        public string? EmergencyContactName { get; set; }
        [Required(ErrorMessage = "Contact number is required")]
        [StringLength(40)]
        public string? EmergencyContactNumber { get; set; }
        [Required(ErrorMessage = "Relation is required")]
        [StringLength(100)]
        public string? EmergencyContactRelation { get; set; }
        [Required(ErrorMessage = "Marital status is required")]
        public int? MaritalStatusId { get; set; }
        [Required(ErrorMessage = "Allergies is required")]
        [StringLength(1000)]
        public string? Allergies { get; set; }
    }

    public class InvitationDetailsViewModel
    {
        public bool IsValid { get; set; }
        public long InvitationId { get; set; }
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int RoleId { get; set; }
        public string RoleCode { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Message { get; set; }
    }

    public class CompleteInvitationViewModel
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        public int TenantId { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,72}$",
            ErrorMessage = "Use 8-72 characters with upper case, lower case, a number and a special character")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm your password")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class ProfileCompletionViewModel
    {
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public string RoleCode { get; set; }
        public bool IsProfileComplete { get; set; }
        public int CompletionPercentage { get; set; }
    }
}