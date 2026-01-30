using System.ComponentModel.DataAnnotations;

namespace FaultReportingSystem.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Kategoria")]
        public string Name { get; set; }

        public ICollection<Ticket>? Tickets { get; set; }
    }
}
