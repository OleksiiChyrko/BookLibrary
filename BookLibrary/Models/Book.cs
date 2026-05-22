namespace BookLibrary.Models
{
    public class Book
    {
        required public string Title { get; set; }
        required public string Author { get; set; }
        public int Pages { get; set; }
    }
}