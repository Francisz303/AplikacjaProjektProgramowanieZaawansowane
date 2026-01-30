using FaultReportingSystem.Data;
using FaultReportingSystem.Models;
using FaultReportingSystem.Services;
using FaultReportingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FaultReportingSystem.Controllers
{
    [Authorize]
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        

        public RolesController(ApplicationDbContext context, UserManager<User> userManager, IUserService userService)
        {
            _context = context;
            _userManager = userManager;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var users = _context.Users;
            if (users.Count() == 1)
            {
                var me = await _userManager.FindByIdAsync(_userService.GetUserId());

                await _userManager.AddToRoleAsync(me, "Administrator");
            }
            else
            {
                Console.WriteLine(users.Count());
            }
            return View();
        }
    }
}
