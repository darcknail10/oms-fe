
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using OMS_WASM.Responses;

namespace OMS_WASM.Services.APIService;

public class APIService : IAPIService
{
    private const int MaxAuthFailRetries = 1;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly HttpClient _httpClient;


    public APIService(HttpClient httpClient, AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider = authenticationStateProvider;
        _httpClient = httpClient;

        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
        );
    }

    public async Task<T> InvokeGetAsync<T>(string uri)
    {
        var retryCount = 0;

        while (true)
            try
            {
                //   var request = new HttpRequestMessage(HttpMethod.Get, uri)
                //.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

                //   var response = await _httpClient.SendAsync(request);

                var response = await _httpClient.GetAsync(uri);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<byte[]> InvokeGetPDF(string uri)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, uri)
                .SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

                var response = await _httpClient.SendAsync(request);

                //var response = await _httpClient.GetAsync(uri);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<byte[]> InvokePostPDF<T>(string uri, T obj)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, uri)
             .SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
                request.Content = JsonContent.Create(obj);

                var response = await _httpClient.SendAsync(request);
                //var response = await _httpClient.PostAsJsonAsync(uri, obj);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<byte[]> InvokePostExcel<T>(string uri, T obj)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, obj);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<byte[]> InvokeGetExcel(string uri)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.GetAsync(uri);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await _httpClient.GetByteArrayAsync(uri);
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<T> InvokePost<T>(string uri, T obj)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, obj);

                
                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<List<string>> InvokeStringPost<T>(string uri, T obj)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, obj);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                var opdData = await response.Content.ReadFromJsonAsync<APIResponse<List<string>>>();

                return opdData.Data;
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }


    public async Task<T> InvokePostAsync<T>(string uri, T obj)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, obj);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<TResponse> InvokePostAsync<TResponse, TPayload>(string uri, TPayload payload)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, payload);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<TResponse>();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<TResponse> InvokeRetPostAsync<TResponse, TPayload>(string uri, TPayload payload)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, payload);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<TResponse>();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task<T> InvokePut<T>(string uri, T obj)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.PutAsJsonAsync(uri, obj);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }

    public async Task InvokeDelete<T>(string uri)
    {
        var retryCount = 0;

        while (true)
            try
            {
                var response = await _httpClient.DeleteAsync(uri);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new UnauthorizedAccessException();

                response.EnsureSuccessStatusCode();
            }
            catch (UnauthorizedAccessException)
            {
                if (retryCount >= MaxAuthFailRetries)
                    throw;

                await _authenticationStateProvider.GetAuthenticationStateAsync();

                retryCount++;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

                throw;
            }
    }
}
