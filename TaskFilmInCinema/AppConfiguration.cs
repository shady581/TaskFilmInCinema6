using TaskFilmInCinema.Utitlies.DBInitilizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using TaskFilmInCinema;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;
using TaskFilmInCinema.Utitlies;


namespace TaskFilmInCinema
{
    public static class AppConfiguration
    {
        public static void RegisterConfig(this IServiceCollection services, string connection)
        {
            services.AddDbContext<ApplicationDbContext>(option =>
            {
                //option.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                //option.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
                option.UseSqlServer(connection);
            });
            services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Password.RequiredLength = 8;
                option.Password.RequireNonAlphanumeric = false;
            })
              .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // services.AddTransient<IEmailSender, EmailSender>();


            services.AddTransient<IEmailSender, EmailSender>();

            services.AddScoped<IRepository<Movie>, Repository<Movie>>();
            services.AddScoped<IRepository<MovieActor>, Repository<MovieActor>>();
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Cinema>, Repository<Cinema>>();
            services.AddScoped<IRepository<Actor>, Repository<Actor>>();
            services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IRepository<Favorite>, Repository<Favorite>>();
            services.AddScoped<IRepository<Booking>, Repository<Booking>>();

            services.AddScoped<IDBInitilizer, DBInitilizer>();

        }
    }
}
