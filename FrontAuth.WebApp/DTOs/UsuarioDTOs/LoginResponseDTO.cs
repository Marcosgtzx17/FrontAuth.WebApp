namespace FrontAuth.WebApp.DTOs.UsuarioDTOs
{
    public class LoginResponseDTO : UsuarioDTO
    {
        public required string Token { get; set; }
    }
}