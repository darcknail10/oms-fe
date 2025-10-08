
using OMS_WASM.DTO;

namespace OMS_WASM.Services.Token
{
    public interface ITokenService
    {
        Task<TokenDto> GetToken();
        Task<string> GetUsernameClaim();
        Task RemoveToken();
        Task SetToken(TokenDto tokenDTO);
    }
}