using System.ComponentModel.DataAnnotations;

namespace Aurelyn.Portal.Models.User
{
    public class InviteUserViewModel
    {
        [Required(ErrorMessage="First name is required")]
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        [Required(ErrorMessage = "Last name is required")]
        public string? LastName { get; set; }
        [Required(ErrorMessage="Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage="Role is required")]
        public int RoleId { get; set; }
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
        public string Token { get; set; }
        public int TenantId { get; set; }
        public string Password { get; set; }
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