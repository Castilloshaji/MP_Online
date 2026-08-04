using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HelpDesk.Tests;

public class TicketControllerTests
{
    private readonly Mock<ITicketRepository> _mockRepo;
    private readonly TicketController _controller;

    public TicketControllerTests()
    {
        _mockRepo = new Mock<ITicketRepository>();
        _controller = new TicketController(_mockRepo.Object);
    }

    #region Mandatory Test Cases

    [Fact]
    public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
    {
        // Arrange
        var sampleTickets = new List<Ticket>
        {
            new Ticket { Id = 1, Title = "Printer Bug", Description = "Printer offline", Priority = "High", Status = "Open", RaisedBy = "Alice" },
            new Ticket { Id = 2, Title = "VPN Issue", Description = "VPN disconnects", Priority = "Medium", Status = "In Progress", RaisedBy = "Bob" }
        };
        _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(sampleTickets);

        // Act
        var result = await _controller.GetAllTickets();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
        Assert.Equal(2, returnTickets.Count);
    }

    [Fact]
    public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
    {
        // Arrange
        var ticketId = 1;
        var sampleTicket = new Ticket { Id = ticketId, Title = "Network Fail", Description = "No internet", Priority = "High", Status = "Open", RaisedBy = "Charlie" };
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync(sampleTicket);

        // Act
        var result = await _controller.GetTicketById(ticketId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTicket = Assert.IsType<Ticket>(okResult.Value);
        Assert.Equal(ticketId, returnTicket.Id);
    }

    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        var ticketId = 999;
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync((Ticket?)null);

        // Act
        var result = await _controller.GetTicketById(ticketId);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
    {
        // Arrange
        var newTicket = new Ticket { Title = "New Monitor", Description = "Screen flickering", Priority = "Low", Status = "Open", RaisedBy = "David" };
        _mockRepo.Setup(repo => repo.CreateTicketAsync(It.IsAny<Ticket>())).ReturnsAsync(10);

        // Act
        var result = await _controller.CreateTicket(newTicket);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTicket = Assert.IsType<Ticket>(okResult.Value);
        Assert.Equal(10, returnTicket.Id);
    }

    [Fact]
    public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
    {
        // Act
        var result = await _controller.CreateTicket(null);

        // Assert
        Assert.IsType<BadRequestResult>(result.Result);
    }

    [Fact]
    public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
    {
        // Arrange
        var status = "Open";
        var sampleTickets = new List<Ticket>
        {
            new Ticket { Id = 1, Title = "Disk Full", Description = "C Drive 99%", Priority = "High", Status = status, RaisedBy = "Eve" }
        };
        _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync(status)).ReturnsAsync(sampleTickets);

        // Act
        var result = await _controller.GetTicketsByStatus(status);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
        Assert.Single(returnTickets);
        Assert.Equal(status, returnTickets[0].Status);
    }

    #endregion

    #region Additional Test Cases

    [Fact]
    public async Task UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful()
    {
        // Arrange
        var ticketId = 1;
        var existingTicket = new Ticket { Id = ticketId, Title = "Old Title", Description = "Old Desc", Priority = "Low", Status = "Open", RaisedBy = "Frank" };
        var updatedTicket = new Ticket { Id = ticketId, Title = "New Title", Description = "New Desc", Priority = "High", Status = "In Progress", RaisedBy = "Frank" };

        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync(existingTicket);
        _mockRepo.Setup(repo => repo.UpdateTicketAsync(It.IsAny<Ticket>())).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.UpdateTicket(ticketId, updatedTicket);

        // Assert
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        var ticketId = 999;
        var ticketToUpdate = new Ticket { Id = ticketId, Title = "Ghost Ticket", Description = "Desc", Priority = "Low", Status = "Open", RaisedBy = "Grace" };
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync((Ticket?)null);

        // Act
        var result = await _controller.UpdateTicket(ticketId, ticketToUpdate);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully()
    {
        // Arrange
        var ticketId = 1;
        var existingTicket = new Ticket { Id = ticketId, Title = "To Delete", Description = "Desc", Priority = "Low", Status = "Open", RaisedBy = "Heidi" };
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync(existingTicket);
        _mockRepo.Setup(repo => repo.DeleteTicketAsync(ticketId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteTicket(ticketId);

        // Assert
        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        var ticketId = 999;
        _mockRepo.Setup(repo => repo.GetTicketByIdAsync(ticketId)).ReturnsAsync((Ticket?)null);

        // Act
        var result = await _controller.DeleteTicket(ticketId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAllTickets_ReturnsEmptyList_WhenNoTicketsExist()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(new List<Ticket>());

        // Act
        var result = await _controller.GetAllTickets();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
        Assert.Empty(returnTickets);
    }

    [Fact]
    public async Task GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketsExist()
    {
        // Arrange
        var status = "NonExistentStatus";
        _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync(status)).ReturnsAsync(new List<Ticket>());

        // Act
        var result = await _controller.GetTicketsByStatus(status);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
        Assert.Empty(returnTickets);
    }

    #endregion
}
