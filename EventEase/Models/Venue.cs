using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EventEase.Models
{
    public class Venue
    {
        [Key]
        public int Venue_Id { get; set; }
        [Required(ErrorMessage = "Venue name is required.")]
        [StringLength(100, ErrorMessage = "Venue name cannot exceed 100 characters.")]
        public string Venue_Name { get; set; } = null!;
        [Required(ErrorMessage = "Description is required.")]
        public string Venue_Description { get; set; } = null!;
        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 1600, ErrorMessage = "Capacity must be between 1 and 1600.")]
        public int Capacity { get; set; }
        [Required(ErrorMessage = "Location is required.")]
        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
        public string Location { get; set; } = null!;
        public string? Venue_Url { get; set; }
        public string? VenueImage { get; set; }
        [NotMapped]
        [Display(Name = "Upload Venue Image")]
        public IFormFile? VenueImageFile { get; set; }
        public List<Booking>? Bookings { get; set; }
    }
}