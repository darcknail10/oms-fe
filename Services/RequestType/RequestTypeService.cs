using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.RequestType
{
    public class RequestTypeService : IRequestTypeService
    {
        private readonly IAPIService _apiService;

        public RequestTypeService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<RequestTypeDto>> GetAllRequestType()
        {
            return await _apiService.InvokeGetAsync<List<RequestTypeDto>>($"api/RequestType/getallreqtype");
        }
    }
}
