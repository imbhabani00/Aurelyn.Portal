using Aurelyn.Portal.Helper;
using Aurelyn.Portal.Models.ChangePasswordViewModel;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.User;
using Aurelyn.Portal.Service.User;
using Microsoft.AspNetCore.Mvc;
using ShopEase.WebApp.Helpers;

namespace Aurelyn.App.Controllers
{
    public class UserController : BaseController
    {
        #region Properties
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        #endregion

        #region Constructor
        public UserController(
            IUserService userService,
            ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        #endregion

        #region Index
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region Profile GET

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            try
            {
                var profile = await _userService.GetProfileAsync();

                if (profile == null)
                {
                    _logger.LogWarning(
                        "Profile not found for current user.");

                    return NotFound("User profile not found.");
                }

                return PartialView("_Profile", profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserController.Profile error");

                return StatusCode(500, "Unable to load user profile.");
            }
        }

        #endregion

        #region ChangePassword GET
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var data = new ChangePasswordViewModel();
            return PartialView("_ChangePassword", data);
        }
        #endregion

        #region ChangePassword POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var apiResponse = new ApiResponse();

            if (!ModelState.IsValid)
            {
                apiResponse.Status = false;
                apiResponse.Message = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? "Invalid input";
                return new ObjectResult(apiResponse);
            }

            try
            {
                apiResponse = await _userService.ChangePasswordAsync(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserController.ChangePassword error");
                apiResponse.Status = false;
                apiResponse.Message = "An error occurred. Please try again.";
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region UpdateProfile

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UserProfileUpdateRequest model)
        {
            var data = new ApiResponse();
            try
            {
                data = await _userService.UpdateProfileAsync(model);
                var profile = await _userService.GetProfileAsync();
                if (profile != null)
                {
                    SessionHelper.SetUserFullName(HttpContext.Session, profile.FullName);
                    SessionHelper.SetUserEmail(HttpContext.Session, profile.Email);
                    SessionHelper.SetUserPhone(HttpContext.Session, profile.PhoneNumber ?? "");
                    SessionHelper.SetInitials(HttpContext.Session, profile.Initials);
                    HttpContext.Session.SetString("ProfileComplete", ProfileHelper.IsComplete(profile) ? "1" : "0");
                    data.Response = profile;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateProfile error"); data.Status = false; data.Message = "An error occurred. Please try again.";
            }
            return new ObjectResult(data);
        }
        #endregion

        #region UpdateProfilePicture

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfilePicture(IFormFile? file)
        {
            var data = new ApiResponse();
            try
            {
                var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();
                data = await _userService.UpdateProfilePictureAsync(file);
                if (data.Status)
                {
                    var profile = await _userService.GetProfileAsync();
                    if (profile != null)
                    {
                        HttpContext.Session.SetString("ProfilePicture", profile.ProfilePictureUrl ?? "");
                        data.Response = profile;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateProfilePicture error");
                data.Status = false; data.Message = "An error occurred. Please try again.";
            }
            return new ObjectResult(data);
        }
        #endregion

        #region GetUserPermissions
        [HttpGet]
        public async Task<IActionResult> GetUserPermissions()
        {
            var permissions = await _userService.GetUserPermissionsAsync();
            return new ObjectResult(permissions);
        }
        #endregion

        #region Invite
        public IActionResult LoadInviteConfirm()
        {
            var data = new InviteUserViewModel();
            return PartialView("_Invite", data);
        }

        public async Task<IActionResult> Invite(InviteUserViewModel model)
        {
            var apiResponse = new ApiResponse();
            try
            {
                apiResponse = await _userService.InviteUserAsync(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserController.Invite error");
                apiResponse.Status = false;
                apiResponse.Message = "An error occurred. Please try again.";
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetInvitationDetails
        [HttpGet]
        public async Task<IActionResult> GetInvitationDetails(string token, int tenantId)
        {
            try
            {
                var invitation = await _userService.GetInvitationDetailsAsync(token, tenantId);

                if (invitation == null || !invitation.IsValid)
                {
                    return View("InvitationInvalid");
                }

                return View("CompleteInvitation", new CompleteInvitationViewModel
                {
                    Token = token,
                    TenantId = tenantId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetInvitationDetails error");
                return View("InvitationInvalid");
            }
        }
        #endregion

        #region CompleteInvitation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteInvitation(CompleteInvitationViewModel model)
        {
            var apiResponse = new ApiResponse();

            if (!ModelState.IsValid)
            {
                apiResponse.Status = false;
                apiResponse.Message = "Please enter valid details.";
                return new ObjectResult(apiResponse);
            }

            try
            {
                apiResponse = await _userService.CompleteInvitationAsync(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CompleteInvitation error");

                apiResponse.Status = false;
                apiResponse.Message = "An error occurred. Please try again.";
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetProfileCompletion
        [HttpGet]
        public async Task<IActionResult> GetProfileCompletion()
        {
            try
            {
                var result = await _userService.GetProfileCompletionAsync();

                if (result == null)
                {
                    return new ObjectResult(new ApiResponse
                    {
                        Status = false,
                        Message = "Unable to retrieve profile completion."
                    });
                }

                return new ObjectResult(new ApiResponse
                {
                    Status = true,
                    Message = "Profile completion retrieved successfully.",
                    Response = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProfileCompletion error");

                return new ObjectResult(new ApiResponse
                {
                    Status = false,
                    Message = "An error occurred. Please try again."
                });
            }
        }
        #endregion

        #region PreviewProfile

        [HttpGet]
        public async Task<IActionResult> PreviewProfile(int userId)
        {
            try
            {
                var data = await _userService.GetUserProfileForVerificationAsync(userId);

                if (data == null)
                {
                    return NotFound();
                }

                return PartialView("_PreviewProfile", data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error while loading user profile for verification. UserId: {UserId}",
                    userId);

                return StatusCode(500, "Unable to load user profile.");
            }
        }

        #endregion

        #region LoadApproveConfirm
        [HttpGet]
        public IActionResult LoadApproveConfirm(int userId)
        {
            return PartialView("_ApproveConfirm", userId);
        }
        #endregion

        #region ApproveProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveProfile(int userId)
        {
            try
            {
                var response = await _userService.ApproveProfileAsync(userId);
                return new ObjectResult(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ApproveProfile error. UserId: {UserId}", userId);

                return new ObjectResult(new ApiResponse
                {
                    Status = false,
                    Message = "Unable to approve profile."
                });
            }
        }
        #endregion

        #region LoadRejectConfirm
        [HttpGet]
        public IActionResult LoadRejectConfirm(int userId)
        {
            return PartialView("_RejectConfirm", userId);
        }
        #endregion

        #region RejectProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectProfile(int userId, string reason)
        {
            try
            {
                var response = await _userService.RejectProfileAsync(userId, reason);
                return new ObjectResult(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RejectProfile error. UserId: {UserId}", userId);

                return new ObjectResult(new ApiResponse
                {
                    Status = false,
                    Message = "Unable to reject profile."
                });
            }
        }
        #endregion

        #region ApplicationUnderReview
        [HttpGet]
        public IActionResult ApplicationUnderReview()
        {
            return PartialView("_ApplicationUnderReview");
        }
        #endregion

        #region List 
        public async Task<IActionResult> List(UserSortWithPageParameters userSortWithPageParameters)
        {
            var data = new UsersViewModelList();
            try
            {
                data = await _userService.GetUsersAsync(userSortWithPageParameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserController.List error");  
            }
            return PartialView("_List",data);
        }
        #endregion
    }
}