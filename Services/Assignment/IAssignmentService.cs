using OMS_WASM.DTO;
using OMS_WASM.Responses;

namespace OMS_WASM.Services.Assignment
{
    public interface IAssignmentService
    {
        Task<List<AssignmentDto>> GetAllStaffWithPending(string fld_site);
        Task<List<AssignmentDto>> GetAssignmentAccToReferenceNo(string fld_referenceNumber);
        Task<APIResponse<AssignmentDto>> InsertAssigment(AssignmentDto request);
    }
}