using System.ComponentModel.DataAnnotations;

namespace TaskFilmInCinema.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public string ApplicationUserId { get; set; } = string.Empty; // الربط مع User

        public int MovieId { get; set; } // الربط مع Movie

        public string MovieName { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public int Seats { get; set; } = 1;

        // Navigation Properties
        public ApplicationUser? ApplicationUser { get; set; }
        public Movie? Movie { get; set; }
    }
}
