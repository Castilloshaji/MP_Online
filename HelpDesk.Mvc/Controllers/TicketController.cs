using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers;

public class TicketController : Controller
{
    private readonly ITicketService _ticketService;

    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // GET: /Ticket/Dashboard or /
    public async Task<IActionResult> Dashboard()
    {
        var tickets = await _ticketService.GetAllTicketsAsync();
        var model = new DashboardViewModel
        {
            TotalTickets = tickets.Count,
            OpenTickets = tickets.Count(t => t.Status.Equals("Open", StringComparison.OrdinalIgnoreCase)),
            ClosedTickets = tickets.Count(t => t.Status.Equals("Closed", StringComparison.OrdinalIgnoreCase)),
            RecentTickets = tickets.OrderByDescending(t => t.CreatedDate).Take(5).ToList()
        };
        return View(model);
    }

    // GET: /Ticket or /Ticket/Index?status=Open
    public async Task<IActionResult> Index(string? status)
    {
        List<Ticket> tickets;
        if (!string.IsNullOrEmpty(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            tickets = await _ticketService.GetTicketsByStatusAsync(status);
            ViewBag.SelectedStatus = status;
        }
        else
        {
            tickets = await _ticketService.GetAllTicketsAsync();
            ViewBag.SelectedStatus = "All";
        }
        return View(tickets);
    }

    // GET: /Ticket/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return View(ticket);
    }

    // GET: /Ticket/Create
    public IActionResult Create()
    {
        var ticket = new Ticket
        {
            Status = "Open", // Hardcoded status per requirements
            CreatedDate = DateTime.UtcNow
        };
        return View(ticket);
    }

    // POST: /Ticket/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        // Enforce hardcoded status for creation
        ticket.Status = "Open";

        if (ModelState.IsValid)
        {
            var result = await _ticketService.CreateTicketAsync(ticket);
            if (result)
            {
                TempData["SuccessMessage"] = "Ticket raised successfully!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Unable to create ticket. Please check Web API connection.");
        }
        return View(ticket);
    }

    // GET: /Ticket/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return View(ticket);
    }

    // POST: /Ticket/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ticket ticket)
    {
        if (id != ticket.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var result = await _ticketService.UpdateTicketAsync(ticket);
            if (result)
            {
                TempData["SuccessMessage"] = "Ticket updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Unable to update ticket. Please check Web API connection.");
        }
        return View(ticket);
    }

    // GET: /Ticket/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return View(ticket);
    }

    // POST: /Ticket/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _ticketService.DeleteTicketAsync(id);
        if (result)
        {
            TempData["SuccessMessage"] = "Ticket deleted successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = "Unable to delete ticket.";
        }
        return RedirectToAction(nameof(Index));
    }
}
