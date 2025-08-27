using System.Collections.Generic;

namespace ImageGalleryDashboard.Models 
{
    // Resim galerisi gösterge tablosu için ana ViewModel.
    // View'e gönderilecek tüm verileri (filtreler, kayıtlar, sayfalama bilgileri) içerir.
    public class ImageDashboardViewModel
    {
        // Kullanıcının uyguladığı aktif filtreleme kriterleri
        public ImageFilterViewModel Filters { get; set; }

        // Filtrelenmiş ve geçerli sayfaya ait resim kartlarının listesi
        public List<ImageCardViewModel> Records { get; set; }

        // Uygulanan filtrelemelere göre toplam bulunan kayıt sayısı (sayfalama öncesi)
        public int TotalCount { get; set; }

        // Toplam sayfa sayısı
        public int TotalPages { get; set; }
    }
}