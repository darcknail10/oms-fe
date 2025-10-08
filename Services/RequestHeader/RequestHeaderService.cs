using OMS_WASM.DTO;
using OMS_WASM.Responses;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.RequestHeader
{
    public class RequestHeaderService : IRequestHeaderService
    {
        private readonly IAPIService _apiService;

        public RequestHeaderService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<APIResponse<RequestHeaderDto>> InsertRequestHeader(RequestHeaderDto request)
        {
            var apiResponse = new APIResponse<RequestHeaderDto>();
            try
            {
                var resp = await _apiService.InvokePostAsync($"api/RequestHeader/insertrequest", request);

                return apiResponse;
            }
            catch (Exception ex) 
            {
                apiResponse.Message = ex.Message;
                apiResponse.Error = true;
                apiResponse.Data = request;

                return apiResponse;
            }
        }
        public async Task<List<RequestHeaderDetailsDto>> GetDTOHeader(string search)
        {
            return await _apiService.InvokeGetAsync<List<RequestHeaderDetailsDto>>($"api/DtoHeader/GetDTOHeader/{search}");
        }
        public async Task<List<RequestHeaderDto>> getAllRequestHeaderSearch(string search)
        {
            return await _apiService.InvokeGetAsync<List<RequestHeaderDto>>($"api/RequestHeader/headersearch/{search}");
        }
        public async Task<List<RequestHeaderDto>> GetAccToUser(string user_role, string indicator, string site, string datefrom, string dateto, string searchval)
        {
            return await _apiService.InvokeGetAsync<List<RequestHeaderDto>>($"api/RequestHeader/user/{user_role}/{indicator}/{site}/{datefrom}/{dateto}/{searchval}");
        }
        public async Task<List<RequestHeaderDto>> GetAllPendingUnitStation(string user_role, string indicator, string site)
        {
            return await _apiService.InvokeGetAsync<List<RequestHeaderDto>>($"api/RequestHeader/userpending/{user_role}/{indicator}/{site}");
        }
        public async Task<APIResponse<List<RequestHeaderDto>>> GetAccToOrderly(string fld_userId, string site, string datefrom, string dateto, string searchval)
        {
            var resp = await _apiService.InvokeGetAsync<APIResponse<List<RequestHeaderDto>>>($"api/RequestHeader/orderly/{fld_userId}/{site}/{datefrom}/{dateto}/{searchval}");

            return resp;
        }
        public async Task<APIResponse<List<RequestHeaderDto>>> GetOrderlyAdminRequest(string indicator, string site, string datefrom, string dateto, string searchval)
        {
            var resp = await _apiService.InvokeGetAsync<APIResponse<List<RequestHeaderDto>>>($"api/RequestHeader/orderlyadmin/{indicator}/{site}/{datefrom}/{dateto}/{searchval}");

            return resp;
        }
        public async Task<RequestHeaderDto> UpdateRequest(RequestHeaderDto request)
        {
            return await _apiService.InvokePut<RequestHeaderDto>($"api/RequestHeader/updaterequest",request);
        }
        public async Task<RequestHeaderDto> UpdateRequestHeaderSetBTR(RequestHeaderDto request)
        {
            return await _apiService.InvokePut<RequestHeaderDto>($"api/RequestHeader/btr", request);
        }
    }
}
