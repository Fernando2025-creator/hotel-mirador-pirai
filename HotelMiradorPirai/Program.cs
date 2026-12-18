using HotelMiradorPirai.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Servicios de MVC y repositorio compartido en memoria.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IReservaRepository, ReservaRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Reservas/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Reservas}/{action=Index}/{id?}");

app.Run();
