using OMS_WASM.DTO;
using OMS_WASM.Responses;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.Assignment
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAPIService _apiService;

        public AssignmentService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<List<AssignmentDto>> GetAssignmentAccToReferenceNo(string fld_referenceNumber)
        {
            return await _apiService.InvokeGetAsync<List<AssignmentDto>>($"api/Assignment/GetAssignmentAccToReferenceNo/{fld_referenceNumber}");
        }
        public async Task<List<AssignmentDto>> GetAllStaffWithPending(string fld_site)
        {
            return await _apiService.InvokeGetAsync<List<AssignmentDto>>($"api/Assignment/GetAllStaffWithPending/{fld_site}");
        }
        public async Task<APIResponse<AssignmentDto>> InsertAssigment(AssignmentDto request)
        {
            var apiResponse = new APIResponse<AssignmentDto>();
            try
            {
                var resp = await _apiService.InvokePostAsync($"api/Assignment/addstaffwithpending", request);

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
    }
}
