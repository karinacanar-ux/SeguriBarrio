using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SeguriBarrio.Data;
using SeguriBarrio.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SeguriBarrioContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<SeguriBarrioContext>()

.AddEntityFrameworkStores<SeguriBarrioContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed de Identity (roles y admin)
await SeguriBarrio.Data.Seed.IdentitySeed.InicializarAsync(app.Services);

// Middleware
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
