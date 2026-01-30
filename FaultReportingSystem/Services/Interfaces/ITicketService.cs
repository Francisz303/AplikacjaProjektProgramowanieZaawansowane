using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;

namespace FaultReportingSystem.Services.Interfaces
{
    public interface ITicketService
    {
        // Wyświetla listę zgłoszeń zalogowanego użytkownika
        public Task<List<Ticket>> GetTicketsList();


        // Lista wyboru kategorii zgłoszenia
        IEnumerable<Category> ChoiceCategory();
        // Dodawanie nowego zgłoszenia
        void CreateTicket(TicketDTO ticketDTO);
        // Zwraca zgłoszenie o podanym Id
        Task<Ticket> GetTicketById(int? id);
        // Usuwanie zgłoszenia
        void DeleteTicket(Ticket ticket);
        // Czy zgłoszenie o danym id istnieje?
        public bool TicketExists(int id);

        // Edytowanie zgłoszenia
        Task UpdateTicketAsync(TicketDTO ticketDTO);


    }
}
