namespace BooksIoWf2026.Service.DTOs.Book
{
    public class BooksGroupByPublisherDto
    {
        public int PublisherId { get; set; }
        public string PublisherName { get; set; } = null!;
        public int TotalBooks { get; set; }
        public int TotalStock { get; set; }
    }
}
