using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EventEase.Models
{
    public class Event
    {
        [Key]
        public int Event_Id { get; set; }
        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100, ErrorMessage = "Event name cannot exceed 100 characters.")]
        public string Event_Name { get; set; } = null!;

        [Required(ErrorMessage = "Event type is required.")]
        [Display (Name = "Event Type")]
        public EventType? EventType { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "End date is required.")]
        public DateTime EndDate { get; set; }

        //public string? EventImage { get; set; }
        //[NotMapped]
        //[Display(Name = "Upload Venue Image")]
        //public IFormFile? EventImageFile { get; set; }

        [Url]
        [Display(Name = "Image")]
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [NotMapped]
        [Display(Name = "Uplaod Image")]
        public IFormFile? ImageFile { get; set; }

        public List<Booking>? Bookings { get; set; }
    }
}