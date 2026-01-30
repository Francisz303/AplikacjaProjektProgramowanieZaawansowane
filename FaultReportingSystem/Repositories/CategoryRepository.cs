using FaultReportingSystem.Data;
using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Xml.Linq;

namespace FaultReportingSystem.Services
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
                _context = context;
        }

        // Zwraca listę kategorii
        public async Task<List<Category>> GetCategoryList()
        {
            return await _context.Categories.ToListAsync();
        }

        // Zwraca listę zgłoszeń danej kategorii
        public async Task<List<Ticket>> GetTicketsListByCategory(int? id)
        {
            return await _context.Tickets.Where(e => e.CategoryId == id).Include(t => t.Category).Include(t => t.CreatedBy).Include(t => t.Status).ToListAsync();
        }

        // Dodawanie nowej kategorii
        public void CreateCategory(Category category)
        {
            _context.Add(category);
            _context.SaveChanges();
        }

        // Zwraca kategorię o podanym Id
        public async Task<Category> GetCategoryById(int? id)
        {
            return await _context.Categories.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Ticket> GetTicketById(int? id)
        {
            return await _context.Tickets.FirstOrDefaultAsync(m => m.Id == id);
        }
        // Edytowanie kategorii
        public void UpdateCategory(Category category)
        {
            _context.Update(category);
            _context.SaveChanges();
        }
        // Zmienia status zgłoszenia
        public void ChangeTicketStatus()
        {
            _context.SaveChanges();

        }



        // Zwraca id kategori zmieniającej status
        public int GetCategoryId(int tickedID)
        {
            return _context.Tickets.Where(t => t.Id == tickedID).Select(t => t.CategoryId).FirstOrDefault();
        }





        // Usuwa kategorię
        public void DeleteCategoryConfirmed(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }



        // Czy kategoria o danym id istnieje?
        public bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
        // Czy zgłoszenie o danym id istnieje?
        public bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }

        public IEnumerable<TicketStatus> ChoiceStatus()
        {
            return  _context.TicketStatuses.ToList();
        }

        

    }
}
