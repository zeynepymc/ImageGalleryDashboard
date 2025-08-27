using ImageGalleryDashboard.Models;
using System.Collections.Generic;

namespace ImageGalleryDashboard.Services 
{

    // Resim verileri üzerinde işlem yapmak için bir servis arayüzü.
    // Dependency Injection (DI) için kullanılır.

    public interface IImageService
    {
        // Belirtilen filtre kriterlerine göre resimleri alır ve sayfalar
        List<ImageCardViewModel> GetFilteredImages(ImageFilterViewModel filter);

        // Belirtilen filtre kriterlerine göre toplam resim sayısını alır (sayfalama öncesi).
        int GetTotalImageCount(ImageFilterViewModel filter);
    }
}