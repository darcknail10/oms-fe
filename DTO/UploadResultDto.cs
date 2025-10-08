namespace OMS_WASM.DTO
{
    public class UploadResultDto
    {
        public int Id { get; set; }
        public string? UserID { get; set; }
        public string? FileName { get; set; }
        public string? StoredFileName { get; set; }
        public string? ContentType { get; set; }
        public string? Status { get; set; }
        public string? ImageBase64string { get; set; }
        public string? Base64string { get; set; }
    }
}
