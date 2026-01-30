using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services.Interfaces;
using System.Threading.Tasks;

namespace FaultReportingSystem.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserService _userService;

        public CategoryService(ICategoryRepository categoryRepository, IUserService userService)
        {
            _categoryRepository = categoryRepository;
            _userService = userService;
        }

        



        // Wyświetla listę kategorii
        public Task<List<Category>> GetCategoryList()
        {
            return _categoryRepository.GetCategoryList();
        }


        // Wyświetla listę zgłoszeń danej kategorii
        public Task<List<Ticket>> GetTicketsListByCategory(int? id)
        {
            return _categoryRepository.GetTicketsListByCategory(id);
        }


        // Dodawanie nowej kategorii
        public void CreateCategory(Category category)
        {
            _categoryRepository.CreateCategory(category);
        }
        // Wyświetla kategorię o podanym Id
        public Task<Category> GetCategoryById(int? id)
        {
            return _categoryRepository.GetCategoryById(id);
        }

        public Task<Ticket> GetTicketById(int? id)
        {
            return _categoryRepository.GetTicketById(id);
        }

        public IEnumerable<TicketStatus> ChoiceStatus()
        {
            return _categoryRepository.ChoiceStatus();
        }


        // Edytowanie kategorii
        public void UpdateCategory(Category category)
        {
            _categoryRepository.UpdateCategory(category);
        }


        // Zmiana statusu zgłoszenia
        public async Task ChangeTicketStatus(TicketStatusDTO ticketStatusDTO)
        {
            var ticket = await _categoryRepository.GetTicketById(ticketStatusDTO.Id);


            ticket.StatusId = ticketStatusDTO.StatusId;

            _categoryRepository.ChangeTicketStatus();
        }

        // Zwraca id kategori zmieniającej status
        public int GetCategoryId(int ticketId)
        {
            return _categoryRepository.GetCategoryId(ticketId);
        }

        
        


        // Usuwa kategorię
        public void DeleteCategoryConfirmed(Category category)
        {
            _categoryRepository.DeleteCategoryConfirmed(category);
        }



        // Czy kategoria o danym id istnieje?
        public bool CategoryExists(int id)
        {
            return _categoryRepository.CategoryExists(id);
        }

        // Czy zgłoszenie o danym id istnieje?
        public bool TicketExists(int id)
        {
            return _categoryRepository.TicketExists(id);
        }


    }
}
