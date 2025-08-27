using ImageGalleryDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ImageGalleryDashboard.Services 
{
    // Bu sınıf, IImageService arayüzünü uygular. Gerçek bir veritabanı kullanmak yerine örnek (mock) veri ile çalışır.
    // Temel amacı, filtreleme ve sayfalama işlemlerini yapmaktır.
    public class ImageService : IImageService
    {
        // Uygulamanın çalışması için gerekli olan tüm örnek resimlerin listesi.
        private readonly List<ImageCardViewModel> _allImages;

        // ImageService sınıfının yapıcı metodu. Örnek verileri başlatır.
        public ImageService()
        {
            _allImages = new List<ImageCardViewModel>
            {
                new ImageCardViewModel { UserId = "USER0001", Tag = "Generation", Location = "ES", Date = new DateTime(2023, 11, 10) },
                new ImageCardViewModel { UserId = "USER0002", Tag = "Optimization", Location = "NI", Date = new DateTime(2023, 05, 27) },
                new ImageCardViewModel { UserId = "USER0003", Tag = "Analytics", Location = "ES", Date = new DateTime(2023, 12, 11) },
                new ImageCardViewModel { UserId = "USER0004", Tag = "Processing", Location = "DE", Date = new DateTime(2023, 01, 15) },
                new ImageCardViewModel { UserId = "USER0005", Tag = "Modeling", Location = "UK", Date = new DateTime(2023, 03, 20) },
                new ImageCardViewModel { UserId = "USER0006", Tag = "Generation", Location = "TR", Date = new DateTime(2023, 04, 01) },
                new ImageCardViewModel { UserId = "USER0007", Tag = "Analytics", Location = "US", Date = new DateTime(2023, 07, 01) },
                new ImageCardViewModel { UserId = "USER0008", Tag = "Optimization", Location = "CA", Date = new DateTime(2023, 08, 15) },
                new ImageCardViewModel { UserId = "USER0009", Tag = "Processing", Location = "FR", Date = new DateTime(2023, 09, 22) },
                new ImageCardViewModel { UserId = "USER0010", Tag = "Modeling", Location = "IT", Date = new DateTime(2023, 10, 30) },
                new ImageCardViewModel { UserId = "USER0011", Tag = "Analytics", Location = "JP", Date = new DateTime(2023, 02, 05) },
                new ImageCardViewModel { UserId = "USER0012", Tag = "Optimization", Location = "AU", Date = new DateTime(2023, 06, 18) },
                new ImageCardViewModel { UserId = "USER0013", Tag = "Generation", Location = "BR", Date = new DateTime(2023, 09, 03) },
                new ImageCardViewModel { UserId = "USER0014", Tag = "Processing", Location = "ZA", Date = new DateTime(2023, 04, 25) },
                new ImageCardViewModel { UserId = "USER0015", Tag = "Modeling", Location = "AR", Date = new DateTime(2023, 11, 11) },
                new ImageCardViewModel { UserId = "USER0016", Tag = "Analytics", Location = "MX", Date = new DateTime(2023, 01, 01) },
                new ImageCardViewModel { UserId = "USER0017", Tag = "Optimization", Location = "NZ", Date = new DateTime(2023, 05, 12) },
                new ImageCardViewModel { UserId = "USER0018", Tag = "Generation", Location = "IE", Date = new DateTime(2023, 07, 07) },
                new ImageCardViewModel { UserId = "USER0019", Tag = "Processing", Location = "PL", Date = new DateTime(2023, 08, 28) },
                new ImageCardViewModel { UserId = "USER0020", Tag = "Modeling", Location = "GR", Date = new DateTime(2023, 12, 01) },
                new ImageCardViewModel { UserId = "USER0021", Tag = "Generation", Location = "CN", Date = new DateTime(2023, 02, 14) },
                new ImageCardViewModel { UserId = "USER0022", Tag = "Optimization", Location = "IN", Date = new DateTime(2023, 03, 08) },
                new ImageCardViewModel { UserId = "USER0023", Tag = "Analytics", Location = "KR", Date = new DateTime(2023, 06, 20) },
                new ImageCardViewModel { UserId = "USER0024", Tag = "Processing", Location = "SE", Date = new DateTime(2023, 09, 10) },
                new ImageCardViewModel { UserId = "USER0025", Tag = "Modeling", Location = "NO", Date = new DateTime(2023, 10, 05) }
            };
        }

        // Belirtilen filtre kriterlerine göre resimleri filtreler ve sayfalar.
        // LINQ sorguları kullanılarak bellek içi liste üzerinde çalışılır.
        public List<ImageCardViewModel> GetFilteredImages(ImageFilterViewModel filter)
        {
            // Tüm resimler üzerinde sorgu başlat
            var query = _allImages.AsQueryable();

            // Tarih filtreleme: Başlangıç tarihi varsa, o tarihten sonrasını al.
            if (filter.StartDate.HasValue)
            {
                // Tarih karşılaştırması için sadece tarih kısmını al.
                query = query.Where(i => i.Date.Date >= filter.StartDate.Value.Date);
            }
            // Tarih filtreleme: Bitiş tarihi varsa, o tarihe kadar olanları al.
            if (filter.EndDate.HasValue)
            {
                // Bitiş tarihini gün sonuna ayarlayarak tüm günü kapsamasını sağlarız.
                // Bu, örneğin 2023-12-11 seçilirse 2023-12-11 23:59:59'a kadar olan kayıtları içerir.
                var endDt = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(i => i.Date.Date <= endDt);
            }

            // İşlem Tipi filtreleme: OperationType boş değilse Tag'e göre filtrele (büyük/küçük harf duyarsız).
            if (!string.IsNullOrEmpty(filter.OperationType))
            {
                query = query.Where(i => i.Tag.Equals(filter.OperationType, StringComparison.OrdinalIgnoreCase));
            }

            // Lokasyon filtreleme: Location boş değilse Lokasyona göre filtrele (büyük/küçük harf duyarsız).
            if (!string.IsNullOrEmpty(filter.Location))
            {
                query = query.Where(i => i.Location.Equals(filter.Location, StringComparison.OrdinalIgnoreCase));
            }

            // Sonuçları tarihe göre azalan sırada sırala (en yeniler üste).
            query = query.OrderByDescending(i => i.Date);

            // Sayfalama: Belirtilen sayfa numarası ve sayfa boyutuna göre kayıtları atla ve al.
            var pagedImages = query.Skip((filter.PageNumber - 1) * filter.PageSize)
                                   .Take(filter.PageSize)
                                   .ToList(); // Sonuçları List<ImageCardViewModel> olarak döndür.

            return pagedImages;
        }

        // Belirtilen filtre kriterlerine göre toplam filtrelenmiş resim sayısını alır.
        // Bu metot, sayfalama yapmadan önceki toplam kayıt sayısını döner.

        
        public int GetTotalImageCount(ImageFilterViewModel filter)
        {
            // Filtreleme mantığı GetFilteredImages ile aynıdır, sadece sayfalama yapılmaz.
            var query = _allImages.AsQueryable();

            if (filter.StartDate.HasValue)
            {
                query = query.Where(i => i.Date.Date >= filter.StartDate.Value.Date);
            }
            if (filter.EndDate.HasValue)
            {
                var endDt = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(i => i.Date.Date <= endDt);
            }

            if (!string.IsNullOrEmpty(filter.OperationType))
            {
                query = query.Where(i => i.Tag.Equals(filter.OperationType, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(filter.Location))
            {
                query = query.Where(i => i.Location.Equals(filter.Location, StringComparison.OrdinalIgnoreCase));
            }

            // Filtrelenmiş kayıtların toplam sayısını döndür.
            return query.Count();
        }
    }
}