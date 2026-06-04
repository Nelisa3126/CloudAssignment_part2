using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        public int Booking_Id { get; set; }
        [Required(ErrorMessage = "Booking date is required.")]
        public DateTime Booking_Date { get; set; }
        [Required(ErrorMessage = "Price is required.")]
        [Range(0, 6000, ErrorMessage = "Price must be between 0 and 6000.")]
        public int? Price { get; set; }
        [Required]
        public int Event_Id { get; set; }
        [Required]
        public int Venue_Id { get; set; }
        public virtual Event? Event { get; set; }
        [ForeignKey("Venue_Id")]
        public virtual Venue? Venue { get; set; }
    }
}