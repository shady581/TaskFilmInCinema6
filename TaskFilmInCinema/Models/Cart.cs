using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskFilmInCinema.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Movie")]
        public int MovieId { get; set; }   // هيرتبط بـ Movie.Mov_Id
        public Movie Movie { get; set; } = null!;

        [ForeignKey("ApplicationUser")]
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; set; } = null!;

        public int Count { get; set; }
        public double Price { get; set; }
    }
}
