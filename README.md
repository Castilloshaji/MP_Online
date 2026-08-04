# HelpDeskManagement - Support Ticket Management System

A complete enterprise-grade **Help Desk Ticket Management System** built using **ASP.NET Core Web API**, **Entity Framework Core**, **Repository Pattern**, **ASP.NET Core MVC** client consuming REST APIs via `HttpClient`, and **xUnit** unit tests with **Moq**.

---

## 📌 Solution Overview

The solution (`HelpDeskManagement`) consists of three primary projects:

| Project Name | Project Type | Description |
| :--- | :--- | :--- |
| **HelpDesk.Api** | ASP.NET Core Web API | Implements RESTful Web APIs, Entity Framework Core with DbContext & Migrations, and the Repository Pattern for database operations. |
| **HelpDesk.Mvc** | ASP.NET Core MVC | Web client consuming `HelpDesk.Api` using a decoupled `HttpClient` service layer. Provides Dashboard, Ticket Creation, Editing, Deletion, and Status Filtering. |
| **HelpDesk.Tests** | xUnit Test Project | Unit test suite mocking `ITicketRepository` with `Moq` to verify controller responses without SQL Server dependency. |

---

## 🛠️ Data Model & Domain Layer

### `Ticket` Entity

```csharp
public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Priority { get; set; }  // Low, Medium, High
    public string Status { get; set; }    // Open, In Progress, Closed
    public string RaisedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}
```

---

## 🚀 Web API Endpoints (`HelpDesk.Api`)

Base Route: `/api/Ticket`

| HTTP Method | API Endpoint URL | Description |
| :--- | :--- | :--- |
| `GET` | `/api/Ticket/All` | Fetch all support tickets |
| `GET` | `/api/Ticket/{id}` | Fetch a specific ticket by ID |
| `POST` | `/api/Ticket` | Create a new support ticket |
| `PUT` | `/api/Ticket/{id}` | Update an existing support ticket |
| `DELETE` | `/api/Ticket/{id}` | Delete a support ticket by ID |
| `GET` | `/api/Ticket/Status/{status}` | Filter tickets by status (`Open`, `In Progress`, `Closed`) |

---

## 💻 MVC Application Features (`HelpDesk.Mvc`)

- **Dashboard**: Interactive cards displaying metrics for Total, Open, and Closed tickets with a recent tickets view.
- **View All Tickets**: Tabular display of all tickets with priority badges and quick actions.
- **Raise New Ticket**: Creation view where `Status` is automatically set/hardcoded to `Open` and `Priority` is selected via dropdown.
- **Edit Ticket**: View allowing modification of Title, Description, Priority, and Status (`Open`, `In Progress`, `Closed`).
- **Delete Ticket**: Confirmation screen for ticket removal.
- **Filter Tickets by Status**: Filter tickets by Status using dropdowns and quick filter buttons.

---

## 🧪 Unit Testing (`HelpDesk.Tests`)

Tests mock `ITicketRepository` using **Moq** to verify `TicketController` API responses without connecting to a physical database.

### Mandatory Test Cases

1. `GetAllTickets_ReturnsOkResult_WhenTicketsExist`
2. `GetTicketById_ReturnsOkResult_WhenTicketExists`
3. `GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist`
4. `CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully`
5. `CreateTicket_ReturnsBadRequest_WhenTicketIsNull`
6. `GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist`

### Additional Test Cases

7. `UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful`
8. `UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist`
9. `DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully`
10. `DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist`
11. `GetAllTickets_ReturnsEmptyList_WhenNoTicketsExist`
12. `GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketsExist`

---

## ⚡ How to Build & Run

### 1. Build Solution
```bash
dotnet build HelpDeskManagement.slnx
```

### 2. Run Unit Tests
```bash
dotnet test HelpDesk.Tests/HelpDesk.Tests.csproj
```

### 3. Run Web API
```bash
cd HelpDesk.Api
dotnet run
```

### 4. Run MVC Frontend
```bash
cd HelpDesk.Mvc
dotnet run
```
