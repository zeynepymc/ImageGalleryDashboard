using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using MongoDB.Bson;
using MongoDB.Driver;
using ImageGalleryDashboard.Services;

namespace ImageGalleryDashboard.Repositories
{
    public class UsersRepository
    {
        private readonly IMongoCollection<BsonDocument> _collection;
        private readonly JSchema _schema;

        public UsersRepository(MongoDbService mongoDbService)
        {
            // MongoDB'den "users" koleksiyonunu al
            _collection = mongoDbService.GetCollection<BsonDocument>("users");

            // Şema dosyasını oku
            var schemaJson = File.ReadAllText(Path.Combine("Schemas", "users.schema.json"));
            _schema = JSchema.Parse(schemaJson);
        }

        public async Task<bool> InsertUserAsync(string jsonData)
        {
            // Gelen veriyi JObject'e çevir
            var jObject = JObject.Parse(jsonData);

            // Şemaya uyuyor mu kontrol et
            if (!jObject.IsValid(_schema, out IList<string> errors))
            {
                Console.WriteLine("Validation failed: " + string.Join(", ", errors));
                return false;
            }

            // MongoDB'ye kaydet
            var document = BsonDocument.Parse(jsonData);
            await _collection.InsertOneAsync(document);
            return true;
        }
    }
}
