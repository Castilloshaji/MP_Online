using System.Net.Http.Json;
using HelpDesk.Mvc.Models;

namespace HelpDesk.Mvc.Services;

public class TicketService : ITicketService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TicketService> _logger;

    public TicketService(HttpClient httpClient, ILogger<TicketService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        try
        {
            var tickets = await _httpClient.GetFromJsonAsync<List<Ticket>>("api/Ticket/All");
            return tickets ?? new List<Ticket>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all tickets");
            return new List<Ticket>();
        }
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<Ticket>($"api/Ticket/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ticket by id {Id}", id);
            return null;
        }
    }

    public async Task<bool> CreateTicketAsync(Ticket ticket)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Ticket", ticket);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ticket");
            return false;
        }
    }

    public async Task<bool> UpdateTicketAsync(Ticket ticket)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Ticket/{ticket.Id}", ticket);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ticket {Id}", ticket.Id);
            return false;
        }
    }

    public async Task<bool> DeleteTicketAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/Ticket/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting ticket {Id}", id);
            return false;
        }
    }

    public async Task<List<Ticket>> GetTicketsByStatusAsync(string status)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(status) || status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                return await GetAllTicketsAsync();
            }
            var tickets = await _httpClient.GetFromJsonAsync<List<Ticket>>($"api/Ticket/Status/{status}");
            return tickets ?? new List<Ticket>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tickets by status {Status}", status);
            return new List<Ticket>();
        }
    }
}
