using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;

namespace FaultReportingSystem.Services.Interfaces
{
    public interface ICategoryService
    {
        // Zwraca listę kategorii
        Task<List<Category>> GetCategoryList();

        // Zwraca listę zgłoszeń danej kategorii
        Task<List<Ticket>> GetTicketsListByCategory(int? id);

        // Dodawanie nowej kategorii
        void CreateCategory(Category category);

        // Zwraca kategorię o podanym Id
        Task<Category> GetCategoryById(int? id);
        Task<Ticket> GetTicketById(int? id);
        IEnumerable<TicketStatus> ChoiceStatus();

        // Edytowanie kategorii
        void UpdateCategory(Category category);
        // Zmienia status zgłoszenia
        Task ChangeTicketStatus(TicketStatusDTO ticketStatusDTO);

        // Zwraca id kategori zmieniającej status
        int GetCategoryId(int id);



        // Usuwa kategorię
        void DeleteCategoryConfirmed(Category category);

        // Czy kategoria o danym id istnieje?
        bool CategoryExists(int id);
        // Czy zgłoszenie o danym id istnieje?
        bool TicketExists(int id);
    }
}
