using System.ComponentModel.DataAnnotations;
namespace EventEase.Models
{
    public class Event
    {
        [Key]
        public int Event_Id { get; set; }
        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100, ErrorMessage = "Event name cannot exceed 100 characters.")]
        public string Event_Name { get; set; } = null!;
        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "End date is required.")]
        public DateTime EndDate { get; set; }
        [Url]
        public string? Event_Url { get; set; }
        public List<Booking>? Bookings { get; set; }
    }
}