using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.OrderlyStaff
{
    public class OrderlyStaffService : IOrderlyStaffService
    {
        private readonly IAPIService _apiService;

        public OrderlyStaffService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<OrderlyStaffDto>> GetAllOrderlyStaff()
        {
            return await _apiService.InvokeGetAsync<List<OrderlyStaffDto>>($"api/OrderlyStaff/GetAllOrderlyStaff");
        }
        public async Task<List<OrderlyStaffDto>> GetAllOrderlyStaffWithSite(string site)
        {
            return await _apiService.InvokeGetAsync<List<OrderlyStaffDto>>($"api/OrderlyStaff/GetAllOrderlyStaffWithSite/{site}");
        }
        public async Task<OrderlyStaffDto> InsertUpdateOrderlyStaff(OrderlyStaffDto request)
        {
            return await _apiService.InvokePostAsync($"api/OrderlyStaff/addorderlystaff", request);
        }
    }
}
