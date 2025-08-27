using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ImageGalleryDashboard.Models 
{
    // Tek bir resim kartının veri modelini temsil eder.
    public class ImageCardViewModel
    {

        // Resmi yükleyen kullanıcının ID'si.
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = null!;


        // Resmin kategorisini veya etiketini temsil eder (örn: "generation", "optimization").
        public string Tag { get; set; } = null!;


        // Resmin yüklendiği veya ilişkili olduğu coğrafi konum (örn: "TR", "ES").
        public string Location { get; set; } = null!;

        // Resmin tarihi
        public DateTime Date { get; set; }

        // Gelecekte eklenebilecek diğer özellikler (örn: resim URL'si, açıklama vb.)
        // public string ImageUrl { get; set; }
        // public string Description { get; set; }
    }
}