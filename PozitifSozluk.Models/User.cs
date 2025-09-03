//Bu sınıf, uygulamanın MongoDB veritabanında saklayacağı kullanıcı verilerinin yapısını tanımlar.
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace PozitifSozluk.Models
{
    public class User :MongoEntity
    {
       
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

    }
}
