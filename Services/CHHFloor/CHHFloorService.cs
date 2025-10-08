using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.CHHFloor
{
    public class CHHFloorService : ICHHFloorService
    {
        private readonly IAPIService _apiService;

        public CHHFloorService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<CHHFloorsDto>> GetChhFloor()
        {
            return await _apiService.InvokeGetAsync<List<CHHFloorsDto>>($"api/ChhFloors/GetChhFloor");
        }
        public async Task<List<CHHFloorsDto>> GetChhFloorAccRefNo(string fld_floorRefNo)
        {
            return await _apiService.InvokeGetAsync<List<CHHFloorsDto>>($"api/ChhFloors/GetChhFloorAccRefNo/{fld_floorRefNo}");
        }
    }
}
