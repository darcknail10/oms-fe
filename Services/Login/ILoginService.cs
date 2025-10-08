using OMS_WASM.DTO;

namespace OMS_WASM.Services.Login
{
    public interface ILoginService
    {
        Task<List<LoginDto>> GetAllUsers();
        Task<List<LoginDto>> GetListUsers(string username);
        Task<List<UserDto>> GetOrderlyUser(string username);
        Task<LoginAuthResponse> Login(LoginRequest login);
        Task<List<UserDto>> RetrieveandUpdateUser(string fld_userId, string fld_area);
    }
}