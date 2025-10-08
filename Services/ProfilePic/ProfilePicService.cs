using OMS_WASM.DTO;
using OMS_WASM.Services.APIService;

namespace OMS_WASM.Services.ProfilePic
{
    public class ProfilePicService : IProfilePicService
    {
        private readonly IAPIService _apiService;

        public ProfilePicService(IAPIService apiService)
        {
            _apiService = apiService;
        }
        public async Task<FileByteArrayObject> LoadImage(string user)
        {
            return await _apiService.InvokeGetAsync<FileByteArrayObject>($"api/ProfilePic/LoadImage/{user}");
        }
        public async Task<List<FileByteArrayObject>> LoadImages(string user)
        {
            return await _apiService.InvokeGetAsync<List<FileByteArrayObject>>($"api/ProfilePic/LoadImages/{user}");
        }
        public async Task<UploadResultDto> UploadUserImage( UploadResultDto uploadres)
        {
            return await _apiService.InvokePostAsync($"api/ProfilePic/UploadUserImage", uploadres);
        }
    }
}
