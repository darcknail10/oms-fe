using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using OMS_WASM.DTO;
using OMS_WASM.Services.Token;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace OMS_WASM
{
    public class LocalAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly HttpClient _http;
        private readonly ITokenService tokenService;


        public LocalAuthenticationStateProvider(ITokenService tokenService, HttpClient httpClient)
        {
            this.tokenService = tokenService;
            _http = httpClient;
        }
        public void StateChanged()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var tokenDTO = await tokenService.GetToken();
            var identity = string.IsNullOrEmpty(tokenDTO?.Token) || tokenDTO?.Expiration < DateTime.Now
                ? new ClaimsIdentity()
                : new ClaimsIdentity(ParseClaimsFromJwt(tokenDTO.Token), "JWT");

            if (tokenDTO != null)
                if (!string.IsNullOrEmpty(tokenDTO.Token))
                {
                    _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenDTO.Token);
                }

            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
#pragma warning disable CS8604 // Possible null reference argument.
            return keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()));
#pragma warning restore CS8604 // Possible null reference argument.
        }
        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}
