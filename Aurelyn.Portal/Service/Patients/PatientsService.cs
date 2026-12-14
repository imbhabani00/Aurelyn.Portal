using Aurelyn.Portal.Configurations;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.Patients;
using Ecommerce.Web.Services.Base;
using Newtonsoft.Json;
using Serilog;
using System.Text;

namespace Aurelyn.Portal.Service.Patients
{
    #region Interface
    public interface IPatientsService
    {
        Task<PatientsViewModelList> GetPatientsAsync(PatientSortWithPageParameters patientSortWithPageParameters);
    }
    #endregion

    public class PatientsService : BaseService, IPatientsService
    {
        #region Constructor
        public PatientsService(
            IHttpClientFactory httpClientFactory,
            AppSettings appSettings,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, appSettings, httpContextAccessor)
        {
        }
        #endregion

        #region GetPatientsAsync
        public async Task<PatientsViewModelList> GetPatientsAsync(PatientSortWithPageParameters patientSortWithPageParameters)
        {
            var data = new PatientsViewModelList();
            try
            {
                if (patientSortWithPageParameters.PageNumber == null || patientSortWithPageParameters.PageNumber < 1)
                    patientSortWithPageParameters.PageNumber = 1;
                if (patientSortWithPageParameters.PageSize == null || patientSortWithPageParameters.PageSize < 1)
                    patientSortWithPageParameters.PageSize = 10;

                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/patients/list?");
                queryBuilder.Append($"PageNumber={patientSortWithPageParameters.PageNumber}&");
                queryBuilder.Append($"PageSize={patientSortWithPageParameters.PageSize}&");
                queryBuilder.Append($"SortParameter={patientSortWithPageParameters.SortParameter}&");
                queryBuilder.Append($"SortDirection={patientSortWithPageParameters.SortDirection}&");
                queryBuilder.Append($"SearchString={patientSortWithPageParameters.SearchString}&");
                queryBuilder.Append($"IsActive={patientSortWithPageParameters.IsActive}");
                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetPatients: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<PatientsViewModelList>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                        data.Patients ??= new();
                        data.TotalCount = result.TotalCount;

                        data.Pager = new Pager(
                            patientSortWithPageParameters.PageNumber,
                            patientSortWithPageParameters.PageSize,
                            result.TotalCount
                        );
                    }
                }
                else
                {
                    Log.Logger.Error("GetPatients: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetPatientsAsync error");
            }
            return data;
        }
        #endregion
    }
}
