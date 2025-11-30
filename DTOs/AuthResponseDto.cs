namespace OrderManagementAPI.DTOs
{
    public class AuthResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
