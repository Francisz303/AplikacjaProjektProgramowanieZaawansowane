using System.ComponentModel.DataAnnotations;

namespace FaultReportingSystem.DTOs
{
    public class TicketStatusDTO
    {
        //Id zgłoszenia
        [Required]
        public int Id { get; set; }
        [Required]
        public int StatusId { get; set; }


    }
}
