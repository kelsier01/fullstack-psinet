

using backend.Context;
using backend.Dtos.UsuarioDtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.UsuarioService
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDBContext _dbContext;

        public UsuarioService(AppDBContext appDBContext)
        {
            _dbContext = appDBContext;
        }

        public async Task<IEnumerable<UsuarioDto>> GetUsuariosAsync()
        {
            return await _dbContext.Usuarios
                .Select(u => new UsuarioDto
                {
                    Id = u.Id,
                    Email = u.Email
                })
                .ToListAsync();
        }

        public async Task<UsuarioDto?> GetUsuarioByIdAsync(int id)
        {
            return await _dbContext.Usuarios
                .Where(u => u.Id == id)
                .Select(u => new UsuarioDto
                {
                    Id = u.Id,
                    Email = u.Email
                })
                .FirstOrDefaultAsync();
        }

        public async Task<UsuarioDto> CreateUsuarioAsync(UsuarioCreateDto createDto)
        {
            if (await _dbContext.Usuarios.AnyAsync(u => u.Email == createDto.Email))
            {
                return null;
            }
            var usuario = new Usuario
            {
                Email = createDto.Email,
                Password = createDto.Password
            };

            _dbContext.Usuarios.Add(usuario);
            await _dbContext.SaveChangesAsync();

            return new UsuarioDto
            {
                Id = usuario.Id,
                Email = usuario.Email
            };
        }

        public async Task<bool> UpdateUsuarioAsync(int id, UsuarioUpdateDto updateDto)
        {
            var usuario = await _dbContext.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return false;
            }

            usuario.Email = updateDto.Email;
            usuario.Password = updateDto.Password;

            _dbContext.Entry(usuario).State = EntityState.Modified;

            try
            {
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUsuarioAsync(int id)
        {
            var usuario = await _dbContext.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return false;
            }

            _dbContext.Usuarios.Remove(usuario);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}