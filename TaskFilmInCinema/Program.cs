using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using TaskFilmInCinema;
using TaskFilmInCinema.Models;
using TaskFilmInCinema.Repositories;
using TaskFilmInCinema.Repositories.NewFolder.IRepositories;
using TaskFilmInCinema.Utitlies;
using TaskFilmInCinema.Utitlies.DBInitilizer;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ إعداد قاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var ConnectionStrings = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.RegisterConfig(ConnectionStrings);

builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));



// ✅ تسجيل DBInitializer بعد الهوية
builder.Services.AddScoped<IDBInitilizer, DBInitilizer>();

// 3️⃣ تسجيل الخدمات
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddTransient<IEmailSender, EmailSender>();

// 4️⃣ تسجيل MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ✅ تنفيذ DBInitializer بشكل صحيح
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<IDBInitilizer>();
    service.Initialize();
}

// 5️⃣ الميدل وير
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// 6️⃣ الخرائط (Routes)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
