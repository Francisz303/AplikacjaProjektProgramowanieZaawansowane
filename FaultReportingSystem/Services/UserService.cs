using FaultReportingSystem.Models;
using FaultReportingSystem.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace FaultReportingSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }
    }
}
