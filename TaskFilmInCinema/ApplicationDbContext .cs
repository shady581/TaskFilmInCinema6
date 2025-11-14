using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.ViewModel;

namespace TaskFilmInCinema
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<MovieActor> MovieActors { get; set; }
        public DbSet<ApplicationUserOTP> ApplicationUserOTPs { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Booking> Bookings { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MovieActor>()
                .HasKey(ma => new { ma.Mov_Id, ma.Act_Id });

            modelBuilder.Entity<MovieActor>()
                .HasOne(ma => ma.Movie)
                .WithMany(m => m.MovieActors)
                .HasForeignKey(ma => ma.Mov_Id);

            modelBuilder.Entity<MovieActor>()
                .HasOne(ma => ma.Actor)
                .WithMany(a => a.MovieActors)
                .HasForeignKey(ma => ma.Act_Id);
        }
        public DbSet<TaskFilmInCinema.ViewModel.LoginVM> LoginVM { get; set; } = default!;
        public DbSet<TaskFilmInCinema.ViewModel.ResendEmailConfirmationVM> ResendEmailConfirmationVM { get; set; } = default!;
        public DbSet<TaskFilmInCinema.ViewModel.ForgetPasswordVM> ForgetPasswordVM { get; set; } = default!;
        public DbSet<TaskFilmInCinema.ViewModel.ValidateOTPVM> ValidateOTPVM { get; set; } = default!;
        public DbSet<TaskFilmInCinema.ViewModel.NewPasswordVM> NewPasswordVM { get; set; } = default!;
    }
}