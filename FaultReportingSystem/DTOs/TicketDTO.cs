using System.ComponentModel.DataAnnotations;

namespace FaultReportingSystem.DTOs
{
    public class TicketDTO
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Tytuł")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Opis")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Kategoria")]
        public int CategoryId { get; set; }
        
    }
}
