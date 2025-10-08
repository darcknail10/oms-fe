using OMS_WASM.DTO;

namespace OMS_WASM.Services.OrderlyStaff
{
    public interface IOrderlyStaffService
    {
        Task<List<OrderlyStaffDto>> GetAllOrderlyStaff();
        Task<List<OrderlyStaffDto>> GetAllOrderlyStaffWithSite(string site);
        Task<OrderlyStaffDto> InsertUpdateOrderlyStaff(OrderlyStaffDto request);
    }
}