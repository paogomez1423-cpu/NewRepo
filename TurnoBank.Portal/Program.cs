using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using TurnoBank.Application;
using TurnoBank.Infrastructure;
using TurnoBank.Infrastructure.Data;
using TurnoBank.Portal.Services;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();

builder.Services.AddControllersWithViews();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("TurnoBank")!);
builder.Services.AddApplication();
builder.Services.AddHostedService<CitaProcesadorHostedService>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
{
    o.Password.RequiredLength = 8;
    o.User.RequireUniqueEmail = true;
    o.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<TurnoBankDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Cuenta/Login";
    o.AccessDeniedPath = "/Cuenta/Login";
});

var app = builder.Build();
await IdentitySeeder.SembrarAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();