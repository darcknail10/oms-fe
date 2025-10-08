using Blazored.LocalStorage;
using OMS_WASM.DTO;
using System.IdentityModel.Tokens.Jwt;

namespace OMS_WASM.Services.Token
{
    public class TokenService : ITokenService
    {
        private readonly ILocalStorageService localStorageService;

        public TokenService(ILocalStorageService localStorageService)
        {
            this.localStorageService = localStorageService;
        }

        public async Task SetToken(TokenDto tokenDTO)
        {
            await localStorageService.SetItemAsync("token", tokenDTO);
        }

        public async Task<TokenDto> GetToken()
        {
            return await localStorageService.GetItemAsync<TokenDto>("token");
        }

        public async Task RemoveToken()
        {
            await localStorageService.RemoveItemAsync("token");
        }

        public async Task<string> GetUsernameClaim()
        {
            var token = await GetToken();

            var jwt = new JwtSecurityToken(token.Token);

            return jwt.Claims.First(c => c.Type == "Username").Value;
        }
    }
}
