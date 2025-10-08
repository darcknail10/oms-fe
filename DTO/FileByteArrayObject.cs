namespace OMS_WASM.DTO
{
    public class FileByteArrayObject
    {
        public string? UserID { get; set; }
        public byte[] FileByteArray { get; set; }
        public string? ContentType { get; set; }
        public string? FileName { get; set; }
        public string? Base64string { get; set; }
    }
}
