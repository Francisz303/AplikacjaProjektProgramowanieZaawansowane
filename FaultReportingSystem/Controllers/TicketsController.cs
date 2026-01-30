using FaultReportingSystem.Data;
using FaultReportingSystem.DTOs;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services;
using FaultReportingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FaultReportingSystem.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {

        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        
        



        // GET: Tickets
        public async Task<IActionResult> Index()
        {
            // Wyświetla listę zgłoszeń zalogowanego użytkownika
            var ticketsList = await _ticketService.GetTicketsList();
            return View(ticketsList);
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Zwraca zgłoszenie o podanym Id
            var ticket = await _ticketService.GetTicketById(id);


            //if (ticketsList == null)
            //{
            //    return NotFound();
            //}

            return View(ticket);
        }

        // GET: Tickets/Create
        public IActionResult Create()
        {
            // Lista wyboru kategorii zgłoszenia
            var categories = _ticketService.ChoiceCategory();
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name");
            return View();
        }






        // POST: Tickets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,CategoryId")] TicketDTO ticketDTO)
        {
            if (!ModelState.IsValid)
            {
                // Lista wyboru kategorii zgłoszenia
                var categories = _ticketService.ChoiceCategory();
                ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", ticketDTO.CategoryId);
                return View(ticketDTO);
                
                
            }
            // Dodawanie nowego zgłoszenia
            _ticketService.CreateTicket(ticketDTO);
            return RedirectToAction(nameof(Index));

        }

        // GET: Tickets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Pobranie zgłoszenia do edycji
            var ticket =await _ticketService.GetTicketById(id);
            //if (ticket == null)
            //{
            //    return NotFound();
            //}
            // Zapamiętanie wyboru kategorii zgłoszenia
            var categories = _ticketService.ChoiceCategory();
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name");
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,CategoryId")] TicketDTO ticketDTO)
        {
            if (id != ticketDTO.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                // Zapamiętanie wyboru kategorii zgłoszenia
                var categories = _ticketService.ChoiceCategory();
                ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", ticketDTO.CategoryId);
                return View(ticketDTO);
            }


            try
            {
                // Edytowanie zgłoszenia
                _ticketService.UpdateTicketAsync(ticketDTO);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Czy zgłoszenie o danym id istnieje?
                if (!_ticketService.TicketExists(ticketDTO.Id))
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

        // GET: Tickets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _ticketService.GetTicketById(id);
            //if (ticket == null)
            //{
            //    return NotFound();
            //}

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            
            var ticket = await _ticketService.GetTicketById(id);
            if (ticket != null)
            {
                // Usuwanie zgłoszenia
                 _ticketService.DeleteTicket(ticket);
            }

            
            return RedirectToAction(nameof(Index));
        }

        
    }
}
