using OMS_WASM.DTO;

namespace OMS_WASM.Services.ProfilePic
{
    public interface IProfilePicService
    {
        Task<FileByteArrayObject> LoadImage(string user);
        Task<List<FileByteArrayObject>> LoadImages(string user);
        Task<UploadResultDto> UploadUserImage(UploadResultDto uploadres);
    }
}