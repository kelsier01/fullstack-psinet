// backend.Services/TicketService.cs
using backend.Context;
using backend.Dtos.ticketDtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.TicketService.TicketService
{
    public class TicketService : ITicketService
    {
        private readonly AppDBContext _dbContext;

        public TicketService(AppDBContext appDBContext)
        {
            _dbContext = appDBContext;
        }

        public async Task<IEnumerable<TicketDto>> GetTicketsAsync()
        {
            return await _dbContext.Tickets
                .Select(t => new TicketDto
                {
                    Id = t.Id,
                    Titulo = t.Titulo,
                    Descripcion = t.Descripcion,
                    Prioridad = t.Prioridad,
                    Estado = t.Estado,
                    FechaCreacion = t.FechaCreacion,
                    UsuarioId = t.UsuarioId,
                    Usuario = t.Usuario
                                        
                }).ToListAsync();
        }

        public async Task<TicketDto?> GetTicketByIdAsync(int id)
        {
            return await _dbContext.Tickets
                .Where(t => t.Id == id)
                .Select(t => new TicketDto
                {
                    Id = t.Id,
                    Titulo = t.Titulo,
                    Descripcion = t.Descripcion,
                    Prioridad = t.Prioridad,
                    Estado = t.Estado,
                    FechaCreacion = t.FechaCreacion,
                    UsuarioId = t.UsuarioId,
                    Usuario = t.Usuario
                }).FirstOrDefaultAsync();
        }

        public async Task<TicketDto> CreateTicketAsync(TicketCreateDto ticketCreateDto)
        {
            var ticket = new Ticket
            {
                Titulo = ticketCreateDto.Titulo,
                Descripcion = ticketCreateDto.Descripcion,
                Prioridad = ticketCreateDto.Prioridad,
                Estado = ticketCreateDto.Estado,
                UsuarioId = ticketCreateDto.UsuarioId,
                FechaCreacion = DateTime.UtcNow
            };

            _dbContext.Tickets.Add(ticket);
            await _dbContext.SaveChangesAsync();

            return new TicketDto
            {
                Id = ticket.Id,
                Titulo = ticket.Titulo,
                Descripcion = ticket.Descripcion,
                Prioridad = ticket.Prioridad,
                Estado = ticket.Estado,
                FechaCreacion = ticket.FechaCreacion,
                UsuarioId = ticket.UsuarioId,
                Usuario = ticket.Usuario
            };
        }

        public async Task<bool> UpdateTicketAsync(int id, TicketUpdateDto ticketUpdateDto)
        {
            var ticket = await _dbContext.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return false;
            }

            ticket.Titulo = ticketUpdateDto.Titulo;
            ticket.Descripcion = ticketUpdateDto.Descripcion;
            ticket.Prioridad = ticketUpdateDto.Prioridad;
            ticket.Estado = ticketUpdateDto.Estado;
            ticket.UsuarioId = ticketUpdateDto.UsuarioId;

            _dbContext.Entry(ticket).State = EntityState.Modified;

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

        public async Task<bool> DeleteTicketAsync(int id)
        {
            var ticket = await _dbContext.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return false;
            }

            _dbContext.Tickets.Remove(ticket);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}