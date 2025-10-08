using OMS_WASM.DTO;

namespace OMS_WASM.Services.RequestType
{
    public interface IRequestTypeService
    {
        Task<List<RequestTypeDto>> GetAllRequestType();
    }
}