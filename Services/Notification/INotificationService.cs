using OMS_WASM.DTO;

namespace OMS_WASM.Services.Notification
{
    public interface INotificationService
    {
        Task<List<AssignmentDto>> GetAllRequestAccToOrderlyAll(string site);
        Task<List<RequestHeaderDto>> GetAllRequestNotifHeaderPending(string site);
    }
}