using System.Text.Json.Serialization;

namespace BookManagement.Models.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        [JsonIgnore]
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
