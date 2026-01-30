using FaultReportingSystem.Data;
using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services;
using FaultReportingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FaultReportingSystem.Controllers
{
    [Authorize(Roles="Administrator")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly ITicketService _ticketService;

        public CategoriesController(ICategoryService categoryService, ITicketService ticketService)
        {
            _categoryService = categoryService;
            _ticketService = ticketService;
        }

       
        public async Task<IActionResult> Index()
        {
            // Wyświetla listę kategorii
            var categoriesList = await _categoryService.GetCategoryList();
            return View(categoriesList);
        }

        
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Wyświetla listę zgłoszeń danej kategorii
            var tickets = await _categoryService.GetTicketsListByCategory(id);


            if (tickets == null)
            {
                return NotFound();
            }

            return View(tickets);
        }

        
        public IActionResult CreateCategory()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory([Bind("Id,Name")] Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
                
                
            }
            // Dodawanie nowej kategorii
            _categoryService.CreateCategory(category);
            return RedirectToAction(nameof(Index));

        }






        // GET: Categories/Edit/5
        public async Task<IActionResult> EditCategory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Wyświetla kategorię o podanym Id
            var category = await _categoryService.GetCategoryById(id);
            //if (category == null)
            //{
            //    return NotFound();
            //}
            return View(category);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, [Bind("Id,Name")] Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }
            
            try
            {
                // Edytowanie kategorii
                _categoryService.UpdateCategory(category);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Czy kategoria o danym id istnieje?
                if (!_categoryService.CategoryExists(category.Id))
                {
                    return NotFound();
                }
                else
                {   
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> ChangeStatus(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _categoryService.GetTicketById(id);

            if (ticket == null)
            {
                return NotFound();
            }

            var status = _categoryService.ChoiceStatus();
            ViewData["StatusId"] = new SelectList(status, "Id", "Name");
            
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, [Bind("Id,StatusId")] TicketStatusDTO ticketStatusDTO)
        {
            if (id != ticketStatusDTO.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(ticketStatusDTO);
            }

            try
            {
                // Zmiana statusu
                _categoryService.ChangeTicketStatus(ticketStatusDTO);
                
            }
            catch (DbUpdateConcurrencyException)
            {
                // Czy kategoria o danym id istnieje?
                if (!_categoryService.TicketExists(ticketStatusDTO.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            int categoryId = _categoryService.GetCategoryId(ticketStatusDTO.Id);

            return RedirectToAction(nameof(Details), new { id = categoryId });
        }





















        // GET: Categories/Delete/5
        public async Task<IActionResult> DeleteCategory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Wyświetla kategorię o podanym Id
            var category = await _categoryService.GetCategoryById(id);

            //if (category == null)
            //{
            //    return NotFound();
            //}

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("DeleteCategory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirmed(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }
            // Wyświetla kategorię o podanym Id
            var category = await _categoryService.GetCategoryById(id);
            if (category != null)
            {
                // Usuwa kategorię
                 _categoryService.DeleteCategoryConfirmed(category);
            }

            return RedirectToAction(nameof(Index));
        }







        // TRZEBA ZROBIĆ USUWANIE TICKETÓW PRZEZ ADMINA ⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️⬇️






        // GET: Categories/Delete/5
        public async Task<IActionResult> DeleteTicket(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Wyświetla zgłoszenie o podanym Id
            var category = await _ticketService.GetTicketById(id);

            //if (category == null)
            //{
            //    return NotFound();
            //}

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("DeleteTicket")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTicketConfirmed(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }
            // Wyświetla zgłoszenie o podanym Id
            var ticket = await _ticketService.GetTicketById(id);
            if (ticket != null)
            {
                // Usuwa kategorię
                _ticketService.DeleteTicket(ticket);
            }

            return RedirectToAction(nameof(Index));
        }







    }
}
