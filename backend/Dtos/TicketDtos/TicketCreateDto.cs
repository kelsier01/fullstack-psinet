using backend.Models;

namespace backend.Dtos.ticketDtos
{
    public class TicketCreateDto
    {
        public required string Titulo { get; set; }
        public required string Descripcion { get; set; }
        public required string Prioridad { get; set; }
        public required string Estado { get; set; }
        public required int UsuarioId { get; set; }
        // Se elimina FechaCreacion
    }
}
