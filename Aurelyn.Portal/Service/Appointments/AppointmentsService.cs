using Aurelyn.Portal.Configurations;
using Aurelyn.Portal.Models.Appointments;
using Aurelyn.Portal.Models.Common;
using Ecommerce.Web.Services.Base;
using Newtonsoft.Json;
using Serilog;
using System.Text;

namespace Aurelyn.Portal.Service.Appointments
{
    public interface IAppointmentsService
    {
        Task<AppointmentsViewModelList> GetAppointmentsAsync(AppointmentSortWithPageParameters appointmentSortWithPageParameters);
    }
    public class AppointmentsService :BaseService , IAppointmentsService
    {
        #region Constructor
        public AppointmentsService(
            IHttpClientFactory httpClientFactory,
            AppSettings appSettings,
            IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, appSettings, httpContextAccessor)
        {
        }
        #endregion

        #region GetAppointmentsAsync
        public async Task<AppointmentsViewModelList> GetAppointmentsAsync(AppointmentSortWithPageParameters appointmentSortWithPageParameters)
        {
            var data = new AppointmentsViewModelList();
            try
            {
                if (appointmentSortWithPageParameters.PageNumber == null || appointmentSortWithPageParameters.PageNumber < 1)
                    appointmentSortWithPageParameters.PageNumber = 1;
                if (appointmentSortWithPageParameters.PageSize == null || appointmentSortWithPageParameters.PageSize < 1)
                    appointmentSortWithPageParameters.PageSize = 10;

                var queryBuilder = new StringBuilder();
                queryBuilder.Append($"{AurelynApiUrl}/api/v{AurelynApiVersion}/appointments/list?");
                queryBuilder.Append($"PageNumber={appointmentSortWithPageParameters.PageNumber}&");
                queryBuilder.Append($"PageSize={appointmentSortWithPageParameters.PageSize}&");
                queryBuilder.Append($"SortParameter={appointmentSortWithPageParameters.SortParameter}&");
                queryBuilder.Append($"SortDirection={appointmentSortWithPageParameters.SortDirection}&");
                queryBuilder.Append($"SearchString={appointmentSortWithPageParameters.SearchString}&");
                queryBuilder.Append($"IsActive={appointmentSortWithPageParameters.IsActive}");
                var endpoint = queryBuilder.ToString();
                var response = await DoHttpGet(endpoint, useAuth: true);
                if (response == null)
                {
                    Log.Logger.Error("GetAppointments: DoHttpGet returned null (token missing in session, or request threw)");
                    return data;
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(content);

                if (apiResponse is { Status: true, Response: not null })
                {
                    var result = JsonConvert.DeserializeObject<AppointmentsViewModelList>(apiResponse.Response.ToString()!);
                    if (result != null)
                    {
                        data = result;
                        data.Appointments ??= new();
                        data.TotalCount = result.TotalCount;

                        data.Pager = new Pager(
                            appointmentSortWithPageParameters.PageNumber,
                            appointmentSortWithPageParameters.PageSize,
                            result.TotalCount
                        );
                    }
                }
                else
                {
                    Log.Logger.Error("GetAppointments: Status false or empty response. Message: {Msg}", apiResponse?.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "GetAppointmentsAsync error");
            }
            return data;
        }
        #endregion
    }
}
