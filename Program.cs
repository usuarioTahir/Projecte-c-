using GameVault.Data;
using GameVault.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "gamevault.db");
builder.Services.AddSingleton(new DatabaseHelper(dbPath));
builder.Services.AddScoped<JuegoService>();
builder.Services.AddScoped<RawgService>();

var app = builder.Build();

var db = app.Services.GetRequiredService<DatabaseHelper>();
db.InicializarBaseDatos();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();