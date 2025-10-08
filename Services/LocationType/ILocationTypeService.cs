using OMS_WASM.DTO;

namespace OMS_WASM.Services.LocationType
{
    public interface ILocationTypeService
    {
        Task<List<LocationTypeDto>> GetAllLocationType();
    }
}