using FaultReportingSystem.Data;
using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using System.Security.Claims;


namespace FaultReportingSystem.Services
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;

        public TicketRepository(ApplicationDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        

        

        // Wyświetla listę zgłoszeń zalogowanego użytkownika
        public async Task<List<Ticket>> GetTicketsList()
        {
            return await _context.Tickets.Where(e => e.CreatedById == _userService.GetUserId()).Include(t => t.Category).Include(t => t.CreatedBy).Include(t => t.Status).ToListAsync();
        }




        // Lista wyboru kategorii zgłoszenia
        public IEnumerable<Category> ChoiceCategory()
        {
            return _context.Categories.ToList();
        }


        // Dodawanie nowego zgłoszenia
        public async Task CreateTicket(Ticket ticket)
        {
            
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
        }

        // Zwraca zgłoszenie o podanym Id
        public async Task<Ticket> GetTicketById(int? id)
        {
            return await _context.Tickets.Include(t => t.Category).Include(t => t.CreatedBy).Include(t => t.Status).FirstOrDefaultAsync(m => m.Id == id);
        }


        // Usuwanie zgłoszenia
        public void DeleteTicket(Ticket ticket)
        {
            _context.Tickets.Remove(ticket);
            _context.SaveChanges();
        }

        // Czy zgłoszenie o danym id istnieje?
        public bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }


        // Edytowanie zgłoszenia
        public void UpdateTicket(Ticket ticket)
        {
            
            _context.SaveChanges();
        }



    }
}
