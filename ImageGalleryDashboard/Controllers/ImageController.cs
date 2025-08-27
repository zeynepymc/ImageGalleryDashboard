
using ImageGalleryDashboard.Models; // ViewModel'ler için gerekli
using ImageGalleryDashboard.Services; // IImageService için gerekli
using Microsoft.AspNetCore.Mvc; // Controller ve IActionResult için gerekli
using System; // Math.Ceiling için gerekli

namespace ImageGalleryDashboard.Controllers 
{

    // Resim galerisi gösterge tablosu ve filtreleme işlemlerini yöneten Controller.
    // Kullanıcıdan gelen istekleri alır, verileri işler ve View'e gönderir.
    // Bu controller, /Image ile başlayan URL'lere yanıt verir.
    public class ImageController : Controller
    {
        
        private readonly IImageService _imageService;

        // ImageController'ın yapıcı metodu.
        // IImageService, görüntüleri sağlayan bir servis (interface).
        // ASP.NET Core, Program.cs içinde tanımlanan AddScoped<IImageService, ImageService>() satırı sayesinde bu servisi otomatik enjekte eder.
        // Böylece Controller, veriyi doğrudan erişmek yerine ayrık (decoupled) olarak bir servisten alır. 
        // Bu da test edilebilirliği ve sürdürülebilirliği artırır.
        public ImageController(IImageService imageService)
        {
            _imageService = imageService;
        }

        // HTTP GET isteklerini işleyen Index Action metodu.
        // Kullanıcıdan gelen filtreleme ve sayfalama kriterlerini alır.
      
        [HttpGet]
        public IActionResult Index(ImageFilterViewModel filter)
        // Bu method, kullanıcı /Image/Index adresine gittiğinde tetiklenir
        {
            // Sayfa numarası veya boyutu geçerli değilse varsayılan değerleri ayarla.
            if (filter.PageNumber < 1) filter.PageNumber = 1;
            if (filter.PageSize < 1) filter.PageSize = 10; // Minimum sayfa boyutu olarak 10 ayarladık

            // Servis aracılığıyla filtrelenmiş ve geçerli sayfaya ait resimleri al.
            var pagedRecords = _imageService.GetFilteredImages(filter);

            // Uygulanan filtrelere göre toplam bulunan resim sayısını al (sayfalama öncesi).
            var totalFilteredCount = _imageService.GetTotalImageCount(filter);

            // Toplam sayfa sayısını hesapla. Math.Ceiling ile yukarı yuvarlama yapılır
            // (örn: 21 kayıt ve 10 sayfa boyutu -> 3 sayfa).
            var totalPages = (int)Math.Ceiling((double)totalFilteredCount / filter.PageSize);

            // View'e gönderilecek ImageDashboardViewModel nesnesini oluştur.
            var model = new ImageDashboardViewModel
            {
                Filters = filter,                // Kullanıcının şu anda uyguladığı filtreler
                Records = pagedRecords,          // Geçerli sayfadaki resim kayıtları
                TotalCount = totalFilteredCount, // Filtrelenmiş toplam kayıt sayısı
                TotalPages = totalPages          // Toplam sayfa sayısı
            };

            // Hazırlanan modeli Index View'ine gönder.
            return View(model);
        }
    }
}