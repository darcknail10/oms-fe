using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.LocationType
{
    public class LocationTypeService : ILocationTypeService
    {
        private readonly IAPIService _apiService;

        public LocationTypeService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<LocationTypeDto>> GetAllLocationType()
        {
            return await _apiService.InvokeGetAsync<List<LocationTypeDto>>($"api/LocationType/GetAllLocationType");
        }
    }
}
