using System;

namespace ImageGalleryDashboard.Models 
{

    // Resim filtreleme ve sayfalama parametrelerini temsil eden model.
    // Controller Action'ına otomatik olarak bağlanır (model binding)
    public class ImageFilterViewModel
    {
        // Filtreleme için başlangıç tarihi. Nullable (boş olabilir) DateTime.
        public DateTime? StartDate { get; set; }

        // Filtreleme için bitiş tarihi. Nullable DateTime.
        public DateTime? EndDate { get; set; }


        // Filtreleme için işlem tipi (ImageCardViewModel'deki Tag ile eşleşir).
        public string OperationType { get; set; } = null!;

        // Filtreleme için lokasyon (ülke kodu).
        public string Location { get; set; } = null!;


        // Gösterilecek sayfanın numarası. Varsayılan değer 1'dir.
        public int PageNumber { get; set; } = 1;

        // Bir sayfada gösterilecek kayıt sayısı. Varsayılan değer 25'dur.
        public int PageSize { get; set; } = 25;
    }
}