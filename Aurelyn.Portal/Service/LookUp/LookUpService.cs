using Aurelyn.Portal.Configurations;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.LookUp;
using Ecommerce.Web.Services.Base;
using Newtonsoft.Json;
using Serilog;
using System.Text;

namespace Aurelyn.Portal.Service.LookUp
{
    #region Interface
    public interface ILookUpService
    {
        Task<LookUpListViewModel> GetRolesTypesAsync();
        Task<LookUpListViewModel> GetRolesAsync(bool forUserCreate);
        Task<LookUpListViewModel> GetDepartmentsAsync();
        Task<LookUpListViewModel> GetGendersAsync();
        Task<LookUpListViewModel> GetMaritalStatusAsync();
        Task<LookUpListViewModel> GetBloodGroupsAsync();
        Task<LookUpListViewModel> GetLocationsAsync();
    }
    #endregion

    public class LookUpService : BaseService, ILookUpService
    {
        #region Properties
        private readonly IHttpContextAccessor _httpContextAccessor;
        #endregion

        #region Constructor
        public LookUpService(
            IHttpClientFactory httpClientFactory,
            AppSettings appSettings,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, appSettings, httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        #region GetRolesAsync
        public async Task<LookUpListViewModel> GetRolesAsync(bool forUserCreate)
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/roles?forUserCreate={forUserCreate}");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetRolesTypesAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion

        #region GetRolesTypesAsync
        public async Task<LookUpListViewModel> GetRolesTypesAsync()
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/roles-types?");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetRolesTypesAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion

        #region GetDepartmentsAsync
        public async Task<LookUpListViewModel> GetDepartmentsAsync()
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/departments?");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetDepartmentsAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion

        #region GetDepartmentsAsync
        public async Task<LookUpListViewModel> GetGendersAsync()
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/genders?");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetGendersAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion

        #region GetMaritalStatusAsync
        public async Task<LookUpListViewModel> GetMaritalStatusAsync()
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/marital-status?");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetMaritalStatusAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion

        #region GetMaritalStatusAsync
        public async Task<LookUpListViewModel> GetBloodGroupsAsync()
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/blood-groups?");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetMaritalStatusAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion

        #region GetLocationsAsync
        public async Task<LookUpListViewModel> GetLocationsAsync()
        {
            var lookupList = new LookUpListViewModel();
            try
            {
                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/lookup/locations?");

                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    return lookupList;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    lookupList = JsonConvert.DeserializeObject<LookUpListViewModel>(apiResponse.Response.ToString()!);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error("GetLocationsAsync: error occured in lookupservice. Message: {Msg}");
            }
            return lookupList;
        }
        #endregion
    }
}