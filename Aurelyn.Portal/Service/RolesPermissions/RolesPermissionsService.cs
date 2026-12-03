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

        //#region GetPermissionMatrixAsync
        //public async Task<RoleMatrixViewModel?> GetPermissionMatrixAsync(int roleId)
        //    => await GetDataAsync<RoleMatrixViewModel>($"{Base}/roles/{roleId}/permissions", "GetPermissionMatrix");
        //#endregion

        //#region SaveRoleAsync
        //public async Task<ApiResponse> SaveRoleAsync(RoleSaveRequest model)
        //    => await PostAsync($"{Base}/roles/save", model, "SaveRole");
        //#endregion

        //#region SetRoleStatusAsync
        //public async Task<ApiResponse> SetRoleStatusAsync(int roleId, bool isActive)
        //    => await PostAsync($"{Base}/roles/{roleId}/status", new RoleStatusRequest { IsActive = isActive }, "SetRoleStatus");
        //#endregion

        //#region DeleteRoleAsync
        //public async Task<ApiResponse> DeleteRoleAsync(int roleId)
        //    => await PostAsync($"{Base}/roles/{roleId}/delete", new { }, "DeleteRole");
        //#endregion

        //#region SaveRolePermissionsAsync
        //public async Task<ApiResponse> SaveRolePermissionsAsync(int roleId, List<int> permissionIds)
        //    => await PostAsync($"{Base}/roles/{roleId}/permissions",
        //                       new RolePermissionsSaveRequest { PermissionIds = permissionIds }, "SaveRolePermissions");
        //#endregion

        //#region Helpers
        //private async Task<T?> GetDataAsync<T>(string endpoint, string op) where T : class
        //{
        //    try
        //    {
        //        Log.Logger.Information("{Op}: calling {Endpoint}", op, endpoint);
        //        var response = await DoHttpGet(endpoint, useAuth: true);
        //        if (response == null)
        //        {
        //            Log.Logger.Error("{Op} NULL #1: DoHttpGet returned null (token missing in session, or request threw)", op);
        //            return null;
        //        }

        //        var content = await response.Content.ReadAsStringAsync();
        //        if (!response.IsSuccessStatusCode)
        //        {
        //            Log.Logger.Error("{Op} NULL #2: status {Status}, body {Body}", op, (int)response.StatusCode, content);
        //            return null;
        //        }

        //        var api = JsonConvert.DeserializeObject<ApiResponse>(content);
        //        if (api == null || api.Status != true)
        //        {
        //            Log.Logger.Error("{Op} NULL #3: ApiResponse null or Status false. Message: {Msg}", op, api?.Message);
        //            return null;
        //        }
        //        if (api.Response == null)
        //        {
        //            Log.Logger.Error("{Op} NULL #4: Response payload is null", op);
        //            return null;
        //        }

        //        return JsonConvert.DeserializeObject<T>(api.Response.ToString()!);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Logger.Error(ex, "{Op} NULL #5: exception", op);
        //        return null;
        //    }
        //}

        //private async Task<ApiResponse> PostAsync(string endpoint, object payload, string op)
        //{
        //    try
        //    {
        //        var response = await DoHttpPost(endpoint, payload, useAuth: true);
        //        if (response == null)
        //            return new ApiResponse { Status = false, Message = "Unable to reach the server." };

        //        var content = await response.Content.ReadAsStringAsync();
        //        if (!response.IsSuccessStatusCode)
        //            Log.Logger.Error("{Op} failed: {Status} - {Body}", op, (int)response.StatusCode, content);

        //        if (string.IsNullOrWhiteSpace(content))
        //            return new ApiResponse { Status = false, Message = $"Server returned {(int)response.StatusCode} with no content." };

        //        return JsonConvert.DeserializeObject<ApiResponse>(content)
        //               ?? new ApiResponse { Status = false, Message = "Invalid server response." };
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Logger.Error(ex, "{Op} error", op);
        //        return new ApiResponse { Status = false, Message = "An error occurred. Please try again." };
        //    }
        //}
        //#endregion
    }
}