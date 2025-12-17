namespace BookManagement.Models.Entities
{
    public class Book
    {
        public Guid Id { get; set; }
        public required string Bookd { get; set; }
        public decimal Prize { get; set; }

        public int AuthorId { get; set; }
        public Author? Author { get; set; }
                                                                                                                                          
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}
