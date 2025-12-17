namespace BookManagement.Models
{
    public class UpdateBookDta
    {
        public required string Bookd { get; set; }

        public decimal Prize { get; set; }

        public string? Author_Name { get; set; }

        public required string Genre { get; set; }
    }
}
