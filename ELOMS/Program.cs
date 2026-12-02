using System.Globalization;
using System.Text.Json.Serialization;
using ELOMS.Data;
using ELOMS.Data.Services;
using ELOMS.Data.Services.Ai;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ELOMS.Models;

// Use one culture everywhere so dates/numbers look the same on every PC (e.g. "Nov 26, 2026", 2.5).
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

// MVC + every POST must carry an anti-forgery token (AJAX sends it in this header).
builder.Services.AddControllersWithViews()
    // Lets AJAX send enums as text, e.g. { "kind": "Leave" }.
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");

// MySQL through Pomelo. The real connection string comes from user-secrets
// (ConnectionStrings:DefaultConnection); appsettings.json only has a password-less default.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

// Cookie authentication with our own users table.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// Business services (CLAUDE.md §3 Services/).
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<LeaveDayCalculator>();
builder.Services.AddSingleton<RequestValidationService>();
builder.Services.AddScoped<LeaveBalanceService>();
builder.Services.AddScoped<ApprovalService>();
builder.Services.AddScoped<RequestQueryService>();

// AI assistant (bonus). Works without a key: the buttons are simply disabled.
builder.Services.AddHttpClient<IAiAssistant, AiAssistant>();

var app = builder.Build();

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

app.Run();
