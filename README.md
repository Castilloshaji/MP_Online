# HelpDeskManagement

## Support Ticket Management System

HelpDeskManagement is a full-stack ASP.NET Core application for recording and managing employee support requests. It was developed as an assignment covering ASP.NET Core Web API, SQL Server with Entity Framework Core, the Repository Pattern, an MVC client using `HttpClient`, unit testing with xUnit and Moq, and GitHub source control.

## Solution Structure

| Project | Purpose |
| --- | --- |
| `HelpDesk.Api` | REST API, Entity Framework Core database access, migrations, and repository implementation. |
| `HelpDesk.Mvc` | MVC web application that consumes the API through a dedicated `HttpClient` service layer. |
| `HelpDesk.Tests` | xUnit test project that uses Moq to test API controller responses without SQL Server. |

## Ticket Model

Each support ticket contains the following fields:

| Field | Description |
| --- | --- |
| `Id` | Unique ticket identifier. |
| `Title` | Short summary of the issue. |
| `Description` | Detailed description of the support request. |
| `Priority` | `Low`, `Medium`, or `High`. |
| `Status` | `Open`, `In Progress`, or `Closed`. |
| `RaisedBy` | Employee who raised the ticket. |
| `CreatedDate` | Date and time the ticket was created. |

## Part 1 - ASP.NET Core Web API

The `HelpDesk.Api` project implements the backend of the application.

- SQL Server is configured through Entity Framework Core and `HelpDeskDbContext`.
- An EF Core migration creates the ticket table and seeds sample data.
- The Repository Pattern separates database operations from the API controller.
- `ITicketRepository` and `TicketRepository` use asynchronous methods for all ticket operations.
- Migrations are applied when the API starts.

### API Endpoints

Base route: `/api/Ticket`

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/Ticket/All` | Returns all tickets. |
| `GET` | `/api/Ticket/{id}` | Returns a ticket by ID. |
| `POST` | `/api/Ticket` | Creates a new ticket. |
| `PUT` | `/api/Ticket/{id}` | Updates an existing ticket. |
| `DELETE` | `/api/Ticket/{id}` | Deletes a ticket. |
| `GET` | `/api/Ticket/Status/{status}` | Returns tickets matching a status. |

## Part 2 - ASP.NET Core MVC Application

The `HelpDesk.Mvc` project is a separate MVC client. It has no direct database access. Instead, `TicketService` communicates with the API through `HttpClient`.

The user interface provides:

- A dashboard showing total, open, and closed ticket counts.
- A recent tickets table with quick access to details.
- A full ticket list with status filters.
- A ticket creation form with a priority dropdown. New tickets are automatically created with status `Open`.
- Ticket details, editing, and deletion screens.
- Status selection for editing and filtering: `Open`, `In Progress`, and `Closed`.
- A modern liquid-glass inspired visual design.

## Part 3 - Unit Testing with xUnit and Moq

`HelpDesk.Tests` tests `TicketController` by mocking `ITicketRepository` with Moq. The tests do not require a SQL Server connection.

Implemented tests include:

1. Get all tickets when tickets exist.
2. Get a ticket by ID when it exists.
3. Return `NotFound` when a ticket does not exist.
4. Create a ticket successfully.
5. Return `BadRequest` when a ticket is null.
6. Get matching tickets by status.
7. Update a ticket successfully or return `NotFound`.
8. Delete a ticket successfully or return `NotFound`.
9. Return empty lists for no tickets or no matching status.

## Part 4 - Git and GitHub

This repository contains the complete source code, solution files, API project, MVC project, test project, database migration files, `.gitignore`, and this README.

Build artifacts such as `bin`, `obj`, and `.vs` are excluded through `.gitignore`.

## Prerequisites

- Visual Studio 2022 or later with the ASP.NET and web development workload.
- .NET 10 SDK.
- SQL Server LocalDB or SQL Server Express.

## Configuration

The API uses the connection string in `HelpDesk.Api/appsettings.json`. The MVC application calls the API address in `HelpDesk.Mvc/appsettings.json`.

The default development addresses are:

- API: `https://localhost:7203/`
- MVC application: `https://localhost:7224/`

## Run the Application

### Visual Studio

1. Open `HelpDeskManagement.sln`.
2. Set `HelpDesk.Api` and `HelpDesk.Mvc` as multiple startup projects.
3. Start the solution with F5 or Ctrl+F5.
4. Open the MVC application in the browser and manage tickets.

### Command Line

Build the solution:

```powershell
dotnet build HelpDeskManagement.sln
```

Run the unit tests:

```powershell
dotnet test HelpDesk.Tests\HelpDesk.Tests.csproj
```

Run the API:

```powershell
cd HelpDesk.Api
dotnet run
```

Run the MVC application in a second terminal:

```powershell
cd HelpDesk.Mvc
dotnet run
```

## Verification

The solution builds successfully and the test project currently contains 13 passing unit tests.
