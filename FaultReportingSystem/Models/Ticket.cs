using System.ComponentModel.DataAnnotations;

namespace FaultReportingSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Tytuł")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Opis")]
        public string Description { get; set; }
        [Display(Name = "Stworzony")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime CreatedAt { get; set; }

        [Display(Name ="Status")]
        public int StatusId { get; set; }
        [Display(Name = "Status")]
        public TicketStatus? Status { get; set; }
        [Display(Name = "Kategoria")]
        public int CategoryId { get; set; }
        [Display(Name = "Kategoria")]
        public Category? Category { get; set; }

        [Display(Name = "Utworzony przez")]
        public string CreatedById { get; set; }
        [Display(Name = "Utworzony przez")]
        public virtual User? CreatedBy { get; set; }
    }
}
