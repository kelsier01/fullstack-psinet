using backend.Models;

namespace backend.Dtos.ticketDtos
{
    public class TicketDto
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public required string Descripcion { get; set; }
        public required string Prioridad { get; set; }
        public required string Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public required int UsuarioId { get; set; }
        public virtual Usuario? Usuario { get; set; }
    }
}
