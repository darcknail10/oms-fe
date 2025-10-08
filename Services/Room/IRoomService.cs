using OMS_WASM.DTO;

namespace OMS_WASM.Services.Room
{
    public interface IRoomService
    {
        Task<List<RoomsDto>> GetAllRooms();
        Task<List<RoomsDto>> GetAllRoomsAccordingToSite(string fld_floor_no, string fld_site);
        Task<List<RoomsDto>> GetAllRoomsAccToID(string fld_room_id);
        Task<List<RoomsDto>> GetAllRoomsAccToLocationTypeId(string fld_locationTypeDetId);
        Task<List<RoomsDto>> GetAllRoomsAccToReferenceNum(string fld_referenceNumber);
        Task<List<RoomsDto>> GetLocationGroupByGroupArea(string fld_group_area, string fld_site);
        Task<List<RoomsDto>> GetLocationTypeDetID(string fld_room_no, string fld_site);
    }
}