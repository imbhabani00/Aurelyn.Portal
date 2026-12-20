using Aurelyn.Portal.Configurations;
using Aurelyn.Portal.Models.ChangePasswordViewModel;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.User;
using Ecommerce.Web.Services.Base;
using Newtonsoft.Json;
using Serilog;
using System.Text;

namespace Aurelyn.Portal.Service.User
{
    #region Interface
    public interface IUserService
    {
        Task<UserDetails?> GetProfileAsync();
        Task<ApiResponse> ChangePasswordAsync(ChangePasswordViewModel model);
        Task<ApiResponse> UpdateProfileAsync(UserProfileUpdateRequest mdodel);
        Task<ApiResponse> UpdateProfilePictureAsync(IFormFile? file);
        Task<UserPermisisonsViewModelList> GetUserPermissionsAsync();
        Task<ApiResponse> InviteUserAsync(InviteUserViewModel model);
        Task<InvitationDetailsViewModel?> GetInvitationDetailsAsync(string token, int tenantId);
        Task<ApiResponse> CompleteInvitationAsync(CompleteInvitationViewModel model);
        Task<ProfileCompletionViewModel?> GetProfileCompletionAsync();
        Task<UsersViewModelList> GetUsersAsync(UserSortWithPageParameters userSortWithPageParameters);
        Task<UserVerificationViewModel?> GetUserProfileForVerificationAsync(int userId);
        Task<ApiResponse> ApproveProfileAsync(int userId);
        Task<ApiResponse> RejectProfileAsync(int userId, string reason);
    }
    #endregion

    public class UserService : BaseService, IUserService
    {
        #region Constructor
        public UserService(
            IHttpClientFactory httpClientFactory,
            AppSettings appSettings,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, appSettings, httpContextAccessor)
        {
        }
        #endregion

        #region GetProfileAsync
        public async Task<UserDetails?> GetProfileAsync()
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/me";
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetProfile NULL #1: DoHttpGet returned null (token missing in session, or request threw)");
                    return null;
                }
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse == null || apiResponse.Status != true)
                {
                    return null;
                }
                if (apiResponse.Response == null)
                {
                    return null;
                }
                return JsonConvert.DeserializeObject<UserDetails>(apiResponse.Response.ToString()!);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetProfile NULL: exception");
                return null;
            }
        }
        #endregion

        #region ChangePasswordAsync
        public async Task<ApiResponse> ChangePasswordAsync(
            ChangePasswordViewModel model)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/change-password";

                var payload = new
                {
                    CurrentPassword = model.CurrentPassword,
                    NewPassword = model.NewPassword,
                    ConfirmPassword = model.ConfirmPassword
                };

                var response = await DoHttpPost(
                    endpoint,
                    payload,
                    useAuth: true);

                if (response == null)
                {
                    return new ApiResponse
                    {
                        Status = false,
                        Message = "Unable to connect to API."
                    };
                }

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Log.Logger.Error(
                        "ChangePasswordAsync failed: {StatusCode} - {Content}",
                        response.StatusCode, content);
                }

                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                return apiResponse ?? new ApiResponse
                {
                    Status = false,
                    Message = "Invalid response"
                };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "UserService.ChangePasswordAsync error");

                return new ApiResponse
                {
                    Status = false,
                    Message = "Error occurred"
                };
            }
        }
        #endregion

        #region UpdateProfileAsync
        public async Task<ApiResponse> UpdateProfileAsync(UserProfileUpdateRequest mdodel)
        {
            var data = new ApiResponse();
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/profile-update";
                var response = await DoHttpPost(endpoint, mdodel, useAuth: true);
                if(response == null)
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(content);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Profile update error");
            }
            return data;
        }
        #endregion

        #region UpdateProfilePictureAsync
        public async Task<ApiResponse> UpdateProfilePictureAsync(IFormFile? file)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/profile-picture-update";

                var response = await DoHttpPostMultipart(endpoint, file, "file", useAuth: true);
                if (response == null)
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };

                var body = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(body))
                    return new ApiResponse { Status = false, Message = $"Server returned {(int)response.StatusCode} with no content." };

                return JsonConvert.DeserializeObject<ApiResponse>(body)
                       ?? new ApiResponse { Status = false, Message = "Invalid server response." };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Profile picture update error");
                return new ApiResponse { Status = false, Message = "An error occurred. Please try again." };
            }   
        }
        #endregion

        #region GetUserPermissions
        public async Task<UserPermisisonsViewModelList> GetUserPermissionsAsync()
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/users-permissions";
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetUserPermissionsAsync NULL #1: DoHttpGet returned null (token missing in session, or request threw)");
                    return new UserPermisisonsViewModelList();
                }
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    Log.Logger.Error("GetUserPermissionsAsync failed: {StatusCode} - {Content}", response.StatusCode, content);
                    return new UserPermisisonsViewModelList();
                }
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);
                if (apiResponse == null || apiResponse.Status != true)
                {
                    Log.Logger.Error("GetUserPermissionsAsync failed: API response is null or status is false");
                    return new UserPermisisonsViewModelList();
                }
                if (apiResponse.Response == null)
                {
                    Log.Logger.Error("GetUserPermissionsAsync failed: API response is null");
                    return new UserPermisisonsViewModelList();
                }
                return JsonConvert.DeserializeObject<UserPermisisonsViewModelList>(apiResponse.Response.ToString()!)
                       ?? new UserPermisisonsViewModelList();
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetUserPermissionsAsync error");
                return new UserPermisisonsViewModelList();
            }
        }
        #endregion

        #region InviteUserAsync
        public async Task<ApiResponse> InviteUserAsync(InviteUserViewModel model)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/invite";
                var response = await DoHttpPost(endpoint, model, useAuth: true);
                if (response == null)
                {
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };
                }
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(content) ?? new ApiResponse { Status = false, Message = "Invalid server response." };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "InviteUserAsync error");
                return new ApiResponse { Status = false, Message = "An error occurred. Please try again." };
            }
        }
        #endregion

        #region GetInvitationDetailsAsync
        public async Task<InvitationDetailsViewModel?> GetInvitationDetailsAsync(
            string token,
            int tenantId)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/invitation-details?token={Uri.EscapeDataString(token)}&tenantId={tenantId}";
                var response = await DoHttpGet(endpoint, useAuth: false);
                if (response == null)
                    return null;
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return null;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);
                if (apiResponse?.Status != true || apiResponse.Response == null)
                    return null;
                return JsonConvert.DeserializeObject<InvitationDetailsViewModel>(
                    apiResponse.Response.ToString()!);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetInvitationDetailsAsync error");
                return null;
            }
        }
        #endregion

        #region CompleteInvitationAsync
        public async Task<ApiResponse> CompleteInvitationAsync(
            CompleteInvitationViewModel model)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/complete-invitation";
                var response = await DoHttpPost(endpoint, model, useAuth: false);
                if (response == null)
                {
                    return new ApiResponse
                    {
                        Status = false,
                        Message = "Unable to reach the server."
                    };
                }
                var content = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<ApiResponse>(content)
                       ?? new ApiResponse
                       {
                           Status = false,
                           Message = "Invalid server response."
                       };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "CompleteInvitationAsync error");
                return new ApiResponse
                {
                    Status = false,
                    Message = "An error occurred. Please try again."
                };
            }
        }
        #endregion

        #region GetProfileCompletionAsync
        public async Task<ProfileCompletionViewModel?> GetProfileCompletionAsync()
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/profile-completion";

                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                    return null;
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return null;
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);
                if (apiResponse?.Status != true || apiResponse.Response == null)
                    return null;
                return JsonConvert.DeserializeObject<ProfileCompletionViewModel>(
                    apiResponse.Response.ToString()!);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetProfileCompletionAsync error");
                return null;
            }
        }
        #endregion

        #region GetUserProfileForVerificationAsync
        public async Task<UserVerificationViewModel?> GetUserProfileForVerificationAsync(int userId)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/preview-profile?userId={userId}";

                var response = await DoHttpGet(endpoint, useAuth: true);

                if (response == null)
                {
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Log.Logger.Error(
                        "GetUserProfileForVerificationAsync failed: {StatusCode} - {Content}",
                        response.StatusCode, content);

                    return null;
                }

                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse == null || apiResponse.Status != true)
                {
                    return null;
                }

                if (apiResponse.Response == null)
                {
                    return null;
                }

                return JsonConvert.DeserializeObject<UserVerificationViewModel>(
                    apiResponse.Response.ToString()!);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex,
                    "GetUserProfileForVerificationAsync error. UserId: {UserId}", userId);

                return null;
            }
        }
        #endregion

        #region ApproveProfileAsync
        public async Task<ApiResponse> ApproveProfileAsync(int userId)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/approve-profile";

                var payload = new
                {
                    UserId = userId
                };

                var response = await DoHttpPost(endpoint, payload, useAuth: true);

                if (response == null)
                {
                    return new ApiResponse
                    {
                        Status = false,
                        Message = "Unable to reach the server."
                    };
                }

                var content = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<ApiResponse>(content)
                       ?? new ApiResponse
                       {
                           Status = false,
                           Message = "Invalid server response."
                       };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "ApproveProfileAsync error. UserId: {UserId}", userId);

                return new ApiResponse
                {
                    Status = false,
                    Message = "An error occurred. Please try again."
                };
            }
        }
        #endregion

        #region RejectProfileAsync
        public async Task<ApiResponse> RejectProfileAsync(int userId, string reason)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/reject-profile";

                var payload = new
                {
                    UserId = userId,
                    Reason = reason
                };

                var response = await DoHttpPost(endpoint, payload, useAuth: true);

                if (response == null)
                {
                    return new ApiResponse
                    {
                        Status = false,
                        Message = "Unable to reach the server."
                    };
                }

                var content = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<ApiResponse>(content)
                       ?? new ApiResponse
                       {
                           Status = false,
                           Message = "Invalid server response."
                       };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "RejectProfileAsync error. UserId: {UserId}", userId);

                return new ApiResponse
                {
                    Status = false,
                    Message = "An error occurred. Please try again."
                };
            }
        }
        #endregion

        #region GetUsersAsync
        public async Task<UsersViewModelList> GetUsersAsync(UserSortWithPageParameters userSortWithPageParameters)
        {
            var data = new UsersViewModelList();
            try
            {
                if (userSortWithPageParameters.PageNumber == null || userSortWithPageParameters.PageNumber < 1)
                    userSortWithPageParameters.PageNumber = 1;
                if (userSortWithPageParameters.PageSize == null || userSortWithPageParameters.PageSize < 1)
                    userSortWithPageParameters.PageSize = 10;

                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/user/list?");
                queryBuilder.Append($"PageNumber={userSortWithPageParameters.PageNumber}&");
                queryBuilder.Append($"PageSize={userSortWithPageParameters.PageSize}&");
                queryBuilder.Append($"SortParameter={userSortWithPageParameters.SortParameter}&");
                queryBuilder.Append($"SortDirection={userSortWithPageParameters.SortDirection}&");
                queryBuilder.Append($"SearchString={userSortWithPageParameters.SearchString}&");
                queryBuilder.Append($"IsActive={userSortWithPageParameters.IsActive}");
                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetUsers: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<UsersViewModelList>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                        data.Users ??= new();
                        data.TotalCount = result.TotalCount;

                        data.Pager = new Pager(
                            userSortWithPageParameters.PageNumber,
                            userSortWithPageParameters.PageSize,
                            result.TotalCount
                        );
                    }
                }
                else
                {
                    Log.Logger.Error("GetUsers: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetUsersAsync error");
            }
            return data;
        }
        #endregion
    }
}