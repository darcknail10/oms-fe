using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.TransportMode
{
    public class TransportModeService : ITransportModeService
    {
        private readonly IAPIService _apiService;

        public TransportModeService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<TransportModeDto>> GetAllTransportModes()
        {
            return await _apiService.InvokeGetAsync<List<TransportModeDto>>($"api/TransportMode/GetAllTransportModes");
        }
    }
}
