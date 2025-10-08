using OMS_WASM.DTO;

namespace OMS_WASM.Services.TransportMode
{
    public interface ITransportModeService
    {
        Task<List<TransportModeDto>> GetAllTransportModes();
    }
}