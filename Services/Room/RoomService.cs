using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.Room
{
    public class RoomService : IRoomService
    {
        private readonly IAPIService _apiService;

        public RoomService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<RoomsDto>> GetAllRooms()
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/getallrooms");
        }
        public async Task<List<RoomsDto>> GetAllRoomsAccordingToSite(string fld_floor_no, string fld_site)
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/getAllroomsaccordingtosite/{fld_floor_no}/{fld_site}");
        }
        public async Task<List<RoomsDto>> GetAllRoomsAccToID(string fld_room_id)
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/getallroomsacctoid/{fld_room_id}");
        }
        public async Task<List<RoomsDto>> GetAllRoomsAccToReferenceNum(string fld_referenceNumber)
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/getallroomsAcctoreferencenum/{fld_referenceNumber}");
        }
        public async Task<List<RoomsDto>> GetAllRoomsAccToLocationTypeId(string fld_locationTypeDetId)
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/getallroomsacctolocationtypeid/{fld_locationTypeDetId}");
        }
        public async Task<List<RoomsDto>> GetLocationGroupByGroupArea(string fld_group_area, string fld_site)
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/GetLocationGroupByGroupArea/{fld_group_area}/{fld_site}");
        }
        public async Task<List<RoomsDto>> GetLocationTypeDetID(string fld_room_no, string fld_site)
        {
            return await _apiService.InvokeGetAsync<List<RoomsDto>>($"api/Rooms/GetLocationTypeDetID/{fld_room_no}/{fld_site}");
        }
    }
}
