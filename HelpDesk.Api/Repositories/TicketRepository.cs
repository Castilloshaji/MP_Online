using HelpDesk.Api.Data;
using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly HelpDeskDbContext _context;

    public TicketRepository(HelpDeskDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _context.Tickets.ToListAsync();
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        return await _context.Tickets.FindAsync(id);
    }

    public async Task<int> CreateTicketAsync(Ticket ticket)
    {
        if (ticket.CreatedDate == default)
        {
            ticket.CreatedDate = DateTime.UtcNow;
        }
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
        return ticket.Id;
    }

    public async Task UpdateTicketAsync(Ticket ticket)
    {
        // The controller may already have loaded this ticket to confirm it exists.
        // Reuse that tracked entity instead of attaching a second Ticket with the
        // same key, which EF Core rejects with a tracking exception.
        var existingTicket = await _context.Tickets.FindAsync(ticket.Id);
        if (existingTicket == null)
        {
            return;
        }

        _context.Entry(existingTicket).CurrentValues.SetValues(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTicketAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket != null)
        {
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
    {
        return await _context.Tickets
            .Where(t => t.Status.ToLower() == status.ToLower())
            .ToListAsync();
    }
}
