namespace LibraryManagement.Models.Dtos
{
    public class BookUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
    }
}
