using backend.Dtos.UsuarioDtos;

namespace backend.Services.UsuarioService
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDto>> GetUsuariosAsync();
        Task<UsuarioDto?> GetUsuarioByIdAsync(int id);
        Task<UsuarioDto> CreateUsuarioAsync(UsuarioCreateDto createDto);
        Task<bool> UpdateUsuarioAsync(int id, UsuarioUpdateDto updateDto);
        Task<bool> DeleteUsuarioAsync(int id);
    }
}
