using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly IAPIService _apiService;

        public NotificationService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<AssignmentDto>> GetAllRequestAccToOrderlyAll(string site)
        {
            return await _apiService.InvokeGetAsync<List<AssignmentDto>>($"api/Notification/GetAllRequestAccToOrderlyAll/{site}");
        }
        public async Task<List<RequestHeaderDto>> GetAllRequestNotifHeaderPending(string site)
        {
            return await _apiService.InvokeGetAsync<List<RequestHeaderDto>>($"api/Notification/GetAllRequestNotifHeaderPending/{site}");
        }
    }
}
