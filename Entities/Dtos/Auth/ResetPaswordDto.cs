namespace ProyectoFinalTecWeb.Entities.Dtos.Auth
{
    public class ResetPasswordDto
    {
        public string Email { get; init; } = string.Empty;
        public required string ForgotAccessToken { get; set; }

        public string NewPassword { get; set; } = string.Empty;
    }
}
