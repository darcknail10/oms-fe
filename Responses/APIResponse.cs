namespace OMS_WASM.Responses
{
    public class APIResponse<T>
    {
        public T Data { get; set; }
        public string Message { get; set; }
        public bool Error { get; set; }
    }
}
