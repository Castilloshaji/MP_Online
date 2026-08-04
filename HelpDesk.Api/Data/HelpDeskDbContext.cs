using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Data;

public class HelpDeskDbContext : DbContext
{
    public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options) : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial tickets
        modelBuilder.Entity<Ticket>().HasData(
            new Ticket
            {
                Id = 1,
                Title = "Printer Not Responding",
                Description = "Office network printer on 2nd floor is offline.",
                Priority = "High",
                Status = "Open",
                RaisedBy = "John Doe",
                CreatedDate = new DateTime(2026, 8, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new Ticket
            {
                Id = 2,
                Title = "VPN Connection Drop",
                Description = "Frequent disconnections when connected to remote VPN.",
                Priority = "Medium",
                Status = "In Progress",
                RaisedBy = "Jane Smith",
                CreatedDate = new DateTime(2026, 8, 2, 11, 30, 0, DateTimeKind.Utc)
            },
            new Ticket
            {
                Id = 3,
                Title = "Software License Renewal",
                Description = "Visual Studio Pro license key expired.",
                Priority = "Low",
                Status = "Closed",
                RaisedBy = "Robert Johnson",
                CreatedDate = new DateTime(2026, 8, 3, 14, 15, 0, DateTimeKind.Utc)
            }
        );
    }
}
