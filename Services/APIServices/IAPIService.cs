namespace OMS_WASM.Services.APIService;

public interface IAPIService
{
    Task InvokeDelete<T>(string uri);

    Task<T> InvokeGetAsync<T>(string uri);

    Task<byte[]> InvokeGetPDF(string uri);

    Task<byte[]> InvokeGetExcel(string uri);

    Task<T> InvokePost<T>(string uri, T obj);

    Task<List<string>> InvokeStringPost<T>(string uri, T obj);

    Task<T> InvokePostAsync<T>(string uri, T obj);

    Task<TResponse> InvokePostAsync<TResponse, TPayload>(string uri, TPayload payload);

    Task<T> InvokePut<T>(string uri, T obj);

    Task<TResponse> InvokeRetPostAsync<TResponse, TPayload>(string uri, TPayload payload);

    Task<byte[]> InvokePostPDF<T>(string uri, T obj);

    Task<byte[]> InvokePostExcel<T>(string uri, T obj);
}
