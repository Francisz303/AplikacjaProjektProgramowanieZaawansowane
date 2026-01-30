using FaultReportingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FaultReportingSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole() { Name = "Administrator", NormalizedName = "ADMINISTRATOR" });

            modelBuilder.Entity<TicketStatus>().HasData(
                new TicketStatus { Id = 1, Name = "Nowe" },
                new TicketStatus { Id = 2, Name = "W trakcie" },
                new TicketStatus { Id = 3, Name = "Wykonane" }
            );
        }
    }
}
