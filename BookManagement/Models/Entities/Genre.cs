using System.Text.Json.Serialization;

namespace BookManagement.Models.Entities
{
    public class Genre
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        [JsonIgnore]
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
