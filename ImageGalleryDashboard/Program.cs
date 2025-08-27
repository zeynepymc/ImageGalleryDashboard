using ImageGalleryDashboard.Models;
using ImageGalleryDashboard.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ImageGalleryDashboard.Repositories;

var builder = WebApplication.CreateBuilder(args);

// MVC Controller'larını ve View'lerini ekle
builder.Services.AddControllersWithViews();

// Projedeki servisleri ekle
builder.Services.AddScoped<IImageService, ImageService>();

// MongoDB ayarlarını yükle
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

//  Mongo servislerini ekle
builder.Services.AddSingleton<MongoDbService>();
builder.Services.AddSingleton<UsersRepository>();

//  Web uygulamasını oluştur
var app = builder.Build();

// ORTAM KONTROLÜ VE HATA YÖNETİMİ
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Middleware zinciri
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Image}/{action=Index}/{id?}");

app.Run();


/* Program.cs'de olması gereken temel şeyler:
 * builder = WebApplication.CreateBuilder(args);
   - ASP.NET uygulamasını başlatır.
   - appsettings.json, ortam ayarları (Development, Production) burada yüklenir.
 * builder.Services.AddControllersWithViews();
   - MVC mimarisini etkinleştirir.
   - Controllers ve Views klasörleri burada devreye girer.
 * builder.Services.AddScoped<IImageService, ImageService>();
   - Dependency Injection (Bağımlılık Enjeksiyonu) tanımı yapılır.
   - Yani: ImageController bir IImageService isterse, otomatik olarak ImageService enjekte edilir.
   - Bu servis senin Services klasöründe tanımlıdır.
   - Ayrıca şunlar da burada olabilir: AddDbContext → Veritabanı bağlantısı varsa, AddAuthentication, AddAuthorization → Giriş/Çıkış işlemleri varsa, AddRazorPages() → Razor Page desteği eklemek istersen
 * Middleware Yapılandırması (app.Use...)
   - ASP.NET Core uygulaması bir pipeline mantığıyla çalışır: gelen istek sırasıyla UseXyz() adımlarından geçer.
       - UseHttpsRedirection() → HTTP → HTTPS
       - UseStaticFiles() → wwwroot klasöründen CSS/JS sunma
       - UseRouting() → Controller-action eşleşmesi
       - UseAuthorization() → Yetkilendirme kontrolü
 * Routing (Yönlendirme)
   - Uygulama ilk açıldığında nereye gideceğini belirler.
 * app.Run();
   - Uygulamanın çalışmasını başlatır.
   - Bundan sonra gelen istekler yukarıdaki middleware zincirinden geçerek işlenir.
 */