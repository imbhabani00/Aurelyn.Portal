namespace Aurelyn.Portal.Models.User
{
    public class UserVerification
    {
        // Common user details
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string ProfileVerificationStatus { get; set; }

        // Doctor profile details
        public string? DoctorCode { get; set; }
        public int? DepartmentId { get; set; }
        public string? Specialization { get; set; }
        public string? DepartmentName { get; set; }
        public string? Qualification { get; set; }
        public string? LicenseNumber { get; set; }
        public decimal? ExperienceYears { get; set; }
        public decimal? ConsultationFee { get; set; }
        public string? Biography { get; set; }
        public DateTime? DoctorDateOfBirth { get; set; }
        public string? DoctorGender { get; set; }

        // Patient profile details
        public string? PatientCode { get; set; }
        public DateTime? PatientDateOfBirth { get; set; }
        public string? PatientGender { get; set; }
        public string? BloodGroup { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactNumber { get; set; }
        public string? EmergencyContactRelation { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Allergies { get; set; }
    }
}
