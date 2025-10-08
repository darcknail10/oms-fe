using OMS_WASM.DTO;
using OMS_WASM.Responses;

namespace OMS_WASM.Services.RequestHeader
{
    public interface IRequestHeaderService
    {
        Task<APIResponse<List<RequestHeaderDto>>> GetAccToOrderly(string fld_userId, string site, string datefrom, string dateto, string searchval);
        Task<List<RequestHeaderDto>> GetAccToUser(string user_role, string indicator, string site, string datefrom, string dateto, string searchval);
        Task<List<RequestHeaderDto>> GetAllPendingUnitStation(string user_role, string indicator, string site);
        Task<List<RequestHeaderDto>> getAllRequestHeaderSearch(string search);
        Task<List<RequestHeaderDetailsDto>> GetDTOHeader(string search);
        Task<APIResponse<List<RequestHeaderDto>>> GetOrderlyAdminRequest(string indicator, string site, string datefrom, string dateto, string searchval);
        Task<APIResponse<RequestHeaderDto>> InsertRequestHeader(RequestHeaderDto request);
        Task<RequestHeaderDto> UpdateRequest(RequestHeaderDto request);
        Task<RequestHeaderDto> UpdateRequestHeaderSetBTR(RequestHeaderDto request);
    }
}