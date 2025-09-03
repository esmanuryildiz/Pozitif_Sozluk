using MongoDB.Bson.Serialization.Attributes;

namespace PozitifSozluk.Models
{
    public class Title : MongoEntity
    {
        
       
        public string? Name { get; set; }
        public string? CreatedByUserId { get; set; }
    }
}
