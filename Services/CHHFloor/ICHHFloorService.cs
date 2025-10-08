using OMS_WASM.DTO;

namespace OMS_WASM.Services.CHHFloor
{
    public interface ICHHFloorService
    {
        Task<List<CHHFloorsDto>> GetChhFloor();
        Task<List<CHHFloorsDto>> GetChhFloorAccRefNo(string fld_floorRefNo);
    }
}