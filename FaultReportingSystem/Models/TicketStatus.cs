using System.ComponentModel.DataAnnotations;

namespace FaultReportingSystem.Models
{
    public class TicketStatus
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Status")]
        public string Name { get; set; }

       

        public ICollection<Ticket>? Tickets { get; set; }
    }
}
