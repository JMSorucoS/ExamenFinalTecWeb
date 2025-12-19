namespace ProyectoFinalTecWeb.Entities.Dtos.Auth
{
    public class ForgotPasswordResponseDto
    {
        public string Email { get; set; } = string.Empty;
        public required string Role { get; set; }
        public required string ForgotAccessToken { get; set; }
        public required string ForgotRefreshToken { get; set; }
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
    }

    public class ForgotUserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
    }
    public class ForgotRefreshRequestDto
    { 
        public required string RefreshToken {  get; set; }
    }
}
