using Microsoft.AspNetCore.Identity;
using NetSentiel.Infrastructure;
using NetSentiel.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// 1) VeritabanÄ± (Infrastructure katmanÄ±ndaki kayÄ±t metodu)
builder.Services.AddInfrastructure(builder.Configuration);

// 2) KayÄ±t/giriÅŸ sistemi (Identity), verileri AppDbContext'e yazar
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
})
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // "Kimsin?" (UseAuthorization'dan Ã–NCE olmalÄ±)
app.UseAuthorization();  // "Buna iznin var mÄ±?"

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages() // Identity'nin hazÄ±r Register/Login sayfalarÄ± iÃ§in
    .WithStaticAssets();

app.Run();
