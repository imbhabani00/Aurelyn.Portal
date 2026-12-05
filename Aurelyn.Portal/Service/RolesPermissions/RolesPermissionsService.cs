using Aurelyn.Portal.Configurations;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.PermissionViewModel;
using Ecommerce.Web.Services.Base;
using Newtonsoft.Json;
using Serilog;
using System.Text;

namespace Aurelyn.Portal.Service.RolesPermissions
{
    #region Interface
    public interface IRolesPermissionService
    {
        Task<RolesViewModelList> GetRolesAsync(RoleSortWithPageParameters parameters);
        Task<ApiResponse> CreateAsync(RolesCreateViewModel rolesCreateViewModel);
        Task<RolesViewModel> GetByIdAsync(int roleId); 
        Task<ApiResponse> RoleDeleteAsync(int roleId);
        Task<ApiResponse> RoleActiveInactiveAsync(int roleId, bool isActive);
        Task<RoleMatrixViewModel> PermissionMatrixAsync(int roleId);
        Task<ApiResponse> PermissionsSaveAsync(PermissionsRequest permissionsRequest);
    }
    #endregion

    public class RolesPermissionsService : BaseService, IRolesPermissionService
    {
        #region Constructor
        public RolesPermissionsService(
            IHttpClientFactory httpClientFactory,
            AppSettings appSettings,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, appSettings, httpContextAccessor)
        {
        }
        #endregion

        #region GetRolesAsync
        public async Task<RolesViewModelList> GetRolesAsync(RoleSortWithPageParameters parameters)
        {
            var data = new RolesViewModelList();
            try
            {
                if (parameters.PageNumber == null || parameters.PageNumber < 1)
                    parameters.PageNumber = 1;
                if (parameters.PageSize == null || parameters.PageSize < 1)
                    parameters.PageSize = 10;

                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/roles?");
                queryBuilder.Append($"PageNumber={parameters.PageNumber}&");
                queryBuilder.Append($"PageSize={parameters.PageSize}&");
                queryBuilder.Append($"SortParameter={parameters.SortParameter}&");
                queryBuilder.Append($"SortDirection={parameters.SortDirection}&");
                queryBuilder.Append($"SearchString={parameters.SearchString}&");
                queryBuilder.Append($"IsActive={parameters.IsActive}");
                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetRoles: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<RolesViewModelList>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                        data.Roles ??= new();
                        data.TotalCount = result.TotalCount;

                        data.Pager = new Pager(
                            parameters.PageNumber,
                            parameters.PageSize,
                            result.TotalCount
                        );
                    }
                }
                else
                {
                    Log.Logger.Error("GetRoles: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Error occurred while fetching roles.");
            }

            return data;
        }
        #endregion

        #region CreateAsync
        public async Task<ApiResponse> CreateAsync(RolesCreateViewModel rolesCreateViewModel)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/save";
                var response = await DoHttpPost(endpoint, rolesCreateViewModel, useAuth: true);
                if (response == null)
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };

                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(content)
                    ?? new ApiResponse { Status = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Role save error");

                return new ApiResponse
                {
                    Status = false,
                    Message = "Error occurred"
                };
            }
        }
        #endregion

        #region GetByIdAsync

        public async Task<RolesViewModel> GetByIdAsync(int roleId)
        {
            var data = new RolesViewModel();
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/role/{roleId}";
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetByIdAsync: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }
                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);
                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<RolesViewModel>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                    }
                }
                else
                {
                    Log.Logger.Error("GetByIdAsync: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Error occurred while fetching role by ID.");
            }
            return data;
        }
        #endregion

        #region RoleDeleteAsync
        public async Task<ApiResponse> RoleDeleteAsync(int roleId)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/role/{roleId}/delete";
                var response = await DoHttpPost(endpoint, new { }, useAuth: true);
                if (response == null)
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(content)
                    ?? new ApiResponse { Status = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Role delete error");
                return new ApiResponse
                {
                    Status = false,
                    Message = "Error occurred"
                };
            }
        }
        #endregion

        #region RoleActiveInactiveAsync
        public async Task<ApiResponse> RoleActiveInactiveAsync(int roleId, bool isActive)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/active-inactive/{roleId}";
                var response = await DoHttpPost(endpoint, isActive, useAuth: true);
                if (response == null)
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(content)
                    ?? new ApiResponse { Status = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Role status change error");
                return new ApiResponse
                {
                    Status = false,
                    Message = "Error occurred"
                };
            }
        }
        #endregion

        #region PermissionMatrixAsync
        public async Task<RoleMatrixViewModel> PermissionMatrixAsync(int roleId)
        {
            var data = new RoleMatrixViewModel();
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/permission-matrix/{roleId}";
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("PermissionMatrixAsync: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }
                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);
                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<RoleMatrixViewModel>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                    }
                }
                else
                {
                    Log.Logger.Error("PermissionMatrixAsync: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Error occurred while fetching permission matrix.");
            }
            return data;
        }
        #endregion

        #region PermissionsSaveAsync
        public async Task<ApiResponse> PermissionsSaveAsync(PermissionsRequest  permissionsRequest)
        {
            try
            {
                var endpoint = $"{AurelynApiUrl}/api/v{AurelynApiVersion}/rolespermissions/permission-matrix-save";
                var response = await DoHttpPost(endpoint, permissionsRequest, useAuth: true);
                if (response == null)
                    return new ApiResponse { Status = false, Message = "Unable to reach the server." };
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(content)
                    ?? new ApiResponse { Status = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "Permission save error");
                return new ApiResponse
                {
                    Status = false,
                    Message = "Error occurred"
                };
            }
        }
        #endregion
    }
}