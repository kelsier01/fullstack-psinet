using backend.Dtos.ticketDtos;

namespace backend.Services.TicketService.TicketService
{
    public interface ITicketService
    {
        Task<IEnumerable<TicketDto>> GetTicketsAsync();
        Task<TicketDto?> GetTicketByIdAsync(int id);
        Task<TicketDto> CreateTicketAsync(TicketCreateDto ticketCreateDto);
        Task<bool> UpdateTicketAsync(int id, TicketUpdateDto ticketUpdateDto);
        Task<bool> DeleteTicketAsync(int id);
    }
}