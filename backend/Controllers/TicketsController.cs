using Microsoft.AspNetCore.Mvc;
using backend.Dtos.ticketDtos;
using backend.Services.TicketService.TicketService;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketDto>>> GetTickets()
        {
            var tickets = await _ticketService.GetTicketsAsync();
            return Ok(tickets);
        }

        [HttpGet("{id}", Name = "GetTicketById")]
        public async Task<ActionResult<TicketDto>> GetTicketByIdAsync(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);

            if (ticket == null)
            {
                return NotFound();
            }
            return Ok(ticket);
        }

        [HttpPost]
        public async Task<ActionResult<TicketDto>> PostTicket(TicketCreateDto ticketCreateDto)
        {
            var newTicket = await _ticketService.CreateTicketAsync(ticketCreateDto);
            return CreatedAtAction("GetTicketById", new { id = newTicket.Id }, newTicket);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTicket(int id, TicketUpdateDto ticketUpdateDto)
        {
            if (id != ticketUpdateDto.Id)
            {
                return BadRequest("El ID de la ruta y el ID del objeto no coinciden.");
            }

            var success = await _ticketService.UpdateTicketAsync(id, ticketUpdateDto);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var success = await _ticketService.DeleteTicketAsync(id);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}