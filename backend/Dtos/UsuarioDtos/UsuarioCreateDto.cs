namespace backend.Dtos.UsuarioDtos
{
    public class UsuarioCreateDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
