using OMS_WASM.DTO;
using OMS_WASM.Pages;
using OMS_WASM.Responses;
using OMS_WASM.Services.APIService;
using System.Net.Http;
using System.Net.Http.Json;

namespace OMS_WASM.Services.Login
{
    public class LoginService : ILoginService
    {
        private readonly IAPIService _apiService;
        private readonly HttpClient _httpClient;

        private HttpClient Http = new HttpClient();
        public LoginService(IAPIService apiService, HttpClient httpClient)
        {
            _apiService = apiService;
            _httpClient = httpClient;
        }

        public async Task<LoginAuthResponse> Login(LoginRequest login)
        {
            //var apiResponse = new LoginAuthResponse();
            try
            {
                var httpMessageResponse = await _httpClient.PostAsJsonAsync<LoginRequest>($"api/Login/user-login", login);


                return await httpMessageResponse.Content.ReadFromJsonAsync<LoginAuthResponse>();
                //apiResponse = await _apiService.InvokePostAsync($"api/Login/user-login",login);
                //return apiResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
        }
        public async Task<List<UserDto>> GetOrderlyUser(string username)
        {
            return await _apiService.InvokeGetAsync<List<UserDto>>($"api/Login/user/" + username);
        }
        public async Task<List<UserDto>> RetrieveandUpdateUser(string fld_userId, string fld_area)
        {
            return await _apiService.InvokeGetAsync<List<UserDto>>($"api/User/getstoredprocuseracctouserid/{fld_userId}/{fld_area}");
        }
        public async Task<List<LoginDto>> GetListUsers(string username)
        {
            return await _apiService.InvokeGetAsync<List<LoginDto>>($"api/Login/loginuser/" + username);
        }
        public async Task<List<LoginDto>> GetAllUsers()
        {
            return await _apiService.InvokeGetAsync<List<LoginDto>>($"api/Login/all");
        }
    }
}
