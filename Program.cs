using Task5.Services;


var builder = WebApplication.CreateBuilder(args);

// =========================
// SERVICES REGISTRATION
// =========================

// MVC
builder.Services.AddControllersWithViews();

// Service 
builder.Services.AddScoped<ISongService, SongService>();

var app = builder.Build();

// =========================
// HTTP PIPELINE
// =========================

// Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// HTTPS
app.UseHttpsRedirection();

// Static files (css, js, etc.)
app.UseStaticFiles();

app.UseRouting();

// Authorization (if needed later)
app.UseAuthorization();

// =========================
// ROUTING
// =========================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();