using UniversitasBackend.Services; // Pastikan namespace sesuai

var builder = WebApplication.CreateBuilder(args);

// Tambahkan service MVC
builder.Services.AddControllersWithViews();

// Tambahkan session service
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // waktu session aktif
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Tambahkan service untuk MongoDB
builder.Services.AddSingleton<MahasiswaService>();
builder.Services.AddSingleton<UserService>();

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// Routing default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mahasiswa}/{action=Index}/{id?}");

app.Run();
