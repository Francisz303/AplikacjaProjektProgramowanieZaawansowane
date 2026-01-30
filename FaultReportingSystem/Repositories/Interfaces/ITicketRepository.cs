using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FaultReportingSystem.Services.Interfaces
{
    public interface ITicketRepository
    {

        // Wyświetla listę zgłoszeń zalogowanego użytkownika
        Task<List<Ticket>> GetTicketsList();


        // Lista wyboru kategorii zgłoszenia
        IEnumerable<Category> ChoiceCategory();
        // Dodawanie nowego zgłoszenia
        Task CreateTicket(Ticket ticket);
        // Zwraca zgłoszenie o podanym Id
        Task<Ticket> GetTicketById(int? id);

        // Usuwanie zgłoszenia
        void DeleteTicket(Ticket ticket);
        // Czy zgłoszenie o danym id istnieje?
        public bool TicketExists(int id);
        // Edytowanie zgłoszenia
        void UpdateTicket(Ticket ticket);












    }
}
