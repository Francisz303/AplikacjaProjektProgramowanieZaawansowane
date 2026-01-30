using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FaultReportingSystem.Services
{
    public class TicketService : ITicketService
    {

        private readonly ITicketRepository _ticketRepository;
        private readonly IUserService _userService;

        public TicketService(ITicketRepository ticketRepository, IUserService userService)
        {
            _ticketRepository = ticketRepository;
            _userService = userService;
        }

       




        // Wyświetla listę zgłoszeń zalogowanego użytkownika
        public Task<List<Ticket>> GetTicketsList()
        {
            return _ticketRepository.GetTicketsList();
        }



        // Lista wyboru kategorii zgłoszenia
        public IEnumerable<Category> ChoiceCategory()
        {
            return _ticketRepository.ChoiceCategory();
        }


        // Dodawanie nowego zgłoszenia
        public void CreateTicket(TicketDTO ticketDTO)
        {

            Ticket ticket = new Ticket
            {
                Id = ticketDTO.Id,
                Title = ticketDTO.Title,
                Description = ticketDTO.Description,
                CategoryId = ticketDTO.CategoryId,
                CreatedById = _userService.GetUserId(),
                CreatedAt = DateTime.UtcNow.Date,
                StatusId = 1 // Domyślny status "Nowe"
            };

            _ticketRepository.CreateTicket(ticket);

        }

        // Zwraca zgłoszenie o podanym Id
        public Task<Ticket> GetTicketById(int? id)
        {
            return _ticketRepository.GetTicketById(id);
        }




        // Edytowanie zgłoszenia
        public async Task UpdateTicketAsync(TicketDTO ticketDTO)
        {
            var ticket = await _ticketRepository.GetTicketById(ticketDTO.Id);

            ticket.Id = ticketDTO.Id;
            ticket.Title = ticketDTO.Title;
            ticket.Description = ticketDTO.Description;
            ticket.CategoryId = ticketDTO.CategoryId;

            _ticketRepository.UpdateTicket(ticket);
        }


        // Usuwanie zgłoszenia
        public void DeleteTicket(Ticket ticket)
        {
            _ticketRepository.DeleteTicket(ticket);
        }

        // Czy zgłoszenie o danym id istnieje?
        public bool TicketExists(int id)
        {
           return _ticketRepository.TicketExists(id);
        }


    } 
}
