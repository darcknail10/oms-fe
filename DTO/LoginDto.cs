namespace OMS_WASM.DTO
{
    public class LoginDto
    {
        public string user_fname { get; set; }
        public string user_lname { get; set; }
        public string user_mname { get; set; }
        public string role { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string site { get; set; }
    }
    public class LoginRequest
    {
        public string username { get; set; }
        public string password { get; set; }
    }
}
