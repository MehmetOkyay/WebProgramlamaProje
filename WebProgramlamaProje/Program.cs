using WebProgramlamaProje.Service;
using Microsoft.EntityFrameworkCore;
using WebProgramlamaProje.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/girisYap";
    options.AccessDeniedPath = "/Hesap/erisimEngellendi";
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IHizmetServis, HizmetServis>();
builder.Services.AddScoped<IVeterinerServis, VeterinerServis>();
builder.Services.AddScoped<IRandevuServis, RandevuServis>();
builder.Services.AddScoped<IEvcilHayvanServis, EvcilHayvanServis>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var rolYoneticisi = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var kullaniciYoneticisi = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    foreach (var rol in new[] {"Admin", "Veteriner", "Üye"})
    {
        if (!rolYoneticisi.RoleExistsAsync(rol).Result)
            rolYoneticisi.CreateAsync(new IdentityRole(rol)).Wait();
    }

    var adminMail = "b241210007@sakarya.edu.tr";

    if (kullaniciYoneticisi.FindByEmailAsync(adminMail).Result == null)
    {
        var admin = new IdentityUser { UserName = adminMail, Email = adminMail, EmailConfirmed = true };

        admin.PasswordHash = kullaniciYoneticisi.PasswordHasher.HashPassword(admin, "sau");
        kullaniciYoneticisi.CreateAsync(admin).Wait();
        kullaniciYoneticisi.AddToRoleAsync(admin, "Admin").Wait();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
