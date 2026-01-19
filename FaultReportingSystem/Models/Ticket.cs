using System.ComponentModel.DataAnnotations;

namespace FaultReportingSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; }

        // Relacje
        public int StatusId { get; set; }
        public TicketStatus Status { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // Użytkownik (pomocniczo)
        public string UserId { get; set; }
    }
}
