//kullanıcıların yazdığı her bir metin parçasını ("entry") temsil edecek bir sınıfa ihtiyacımız var.
using MongoDB.Bson.Serialization.Attributes;

namespace PozitifSozluk.Models

{
    public class Entry:MongoEntity
    {
       
        public string? Title{ get; set; }
        public string? Content { get; set; }
        public string? AuthorId { get; set; }
        public string? TitleId { get; set; }
    }
}
