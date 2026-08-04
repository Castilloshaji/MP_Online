using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly ITicketRepository _repository;

    public TicketController(ITicketRepository repository)
    {
        _repository = repository;
    }

    // GET /api/Ticket/All
    [HttpGet("All")]
    public async Task<ActionResult<List<Ticket>>> GetAllTickets()
    {
        var tickets = await _repository.GetAllTicketsAsync();
        return Ok(tickets);
    }

    // GET /api/Ticket/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> GetTicketById(int id)
    {
        var ticket = await _repository.GetTicketByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    // POST /api/Ticket
    [HttpPost]
    public async Task<ActionResult<Ticket>> CreateTicket([FromBody] Ticket? ticket)
    {
        if (ticket == null)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdId = await _repository.CreateTicketAsync(ticket);
        ticket.Id = createdId;
        return Ok(ticket);
    }

    // PUT /api/Ticket/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateTicket(int id, [FromBody] Ticket? ticket)
    {
        if (ticket == null || id != ticket.Id)
        {
            return BadRequest();
        }

        var existingTicket = await _repository.GetTicketByIdAsync(id);
        if (existingTicket == null)
        {
            return NotFound();
        }

        await _repository.UpdateTicketAsync(ticket);
        return Ok();
    }

    // DELETE /api/Ticket/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteTicket(int id)
    {
        var existingTicket = await _repository.GetTicketByIdAsync(id);
        if (existingTicket == null)
        {
            return NotFound();
        }

        await _repository.DeleteTicketAsync(id);
        return Ok();
    }

    // GET /api/Ticket/Status/{status}
    [HttpGet("Status/{status}")]
    public async Task<ActionResult<List<Ticket>>> GetTicketsByStatus(string status)
    {
        var tickets = await _repository.GetTicketsByStatusAsync(status);
        return Ok(tickets);
    }
}
