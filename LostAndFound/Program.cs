using LostAndFound.Data;
using LostAndFound.Repositories.Base;
using LostAndFound.Repositories.LostItems;
using LostAndFound.Repositories.Roles;
using LostAndFound.Repositories.Users;
using LostAndFound.Security;
using LostAndFound.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using LostAndFound.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ILostItemRepository, LostItemRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.Name = "LostAndFound.Auth";
        options.Cookie.HttpOnly = true;
    });

builder.Services.AddAuthorization(options =>
{
    foreach (string permission in PermissionsNames.All)
    {
        options.AddPolicy(permission,
            policy => policy.RequireClaim(
                PermissionsNames.ClaimType, permission));
    }
});

builder.Services.AddScoped<ImageService>();
builder.Services.AddSingleton<PasswordService>();
var app = builder.Build();




// Configure the HTTP request pipeline.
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
//pattern: "{controller=Home}/{action=Index}/{id?}");
pattern: "{controller=Account}/{action=Login}/{id?}");
// pattern: "{controller=Tags}/{action=Index}/{id?}");

app.Run();
