using Aurelyn.Portal.Configurations;
using Aurelyn.Portal.Models.Common;
using Aurelyn.Portal.Models.Doctors;
using Ecommerce.Web.Services.Base;
using Newtonsoft.Json;
using Serilog;
using System.Text;

namespace Aurelyn.Portal.Service.Doctors
{
    public interface IDoctorsService
    {
        Task<DoctorsViewModelList> GetDoctorsAsync(DoctorSortWithPageParameters doctorSortWithPageParameters);
    }
    public class DoctorsService : BaseService , IDoctorsService
    {
        #region Constructor
        public DoctorsService(
            IHttpClientFactory httpClientFactory,
            AppSettings appSettings,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, appSettings, httpContextAccessor)
        {
        }
        #endregion

        #region GetDoctorsAsync
        public async Task<DoctorsViewModelList> GetDoctorsAsync(DoctorSortWithPageParameters doctorSortWithPageParameters)
        {
            var data = new DoctorsViewModelList();
            try
            {
                if (doctorSortWithPageParameters.PageNumber == null || doctorSortWithPageParameters.PageNumber < 1)
                    doctorSortWithPageParameters.PageNumber = 1;
                if (doctorSortWithPageParameters.PageSize == null || doctorSortWithPageParameters.PageSize < 1)
                    doctorSortWithPageParameters.PageSize = 10;

                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/doctors/list?");
                queryBuilder.Append($"PageNumber={doctorSortWithPageParameters.PageNumber}&");
                queryBuilder.Append($"PageSize={doctorSortWithPageParameters.PageSize}&");
                queryBuilder.Append($"SortParameter={doctorSortWithPageParameters.SortParameter}&");
                queryBuilder.Append($"SortDirection={doctorSortWithPageParameters.SortDirection}&");
                queryBuilder.Append($"SearchString={doctorSortWithPageParameters.SearchString}&");
                queryBuilder.Append($"IsActive={doctorSortWithPageParameters.IsActive}");
                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetDoctors: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<DoctorsViewModelList>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                        data.Doctors ??= new();
                        data.TotalCount = result.TotalCount;

                        data.Pager = new Pager(
                            doctorSortWithPageParameters.PageNumber,
                            doctorSortWithPageParameters.PageSize,
                            result.TotalCount
                        );
                    }
                }
                else
                {
                    Log.Logger.Error("GetDoctors: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetDoctorsAsync error");
            }
            return data;
        }
        #endregion
    }
}
