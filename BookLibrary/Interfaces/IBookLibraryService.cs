using BookLibrary.Models;

namespace BookLibrary.Interfaces
{
    public interface IBookLibraryService
    {
        void LoadFromXml(string path);

        void SaveToXml(string path);

        void AddBook(Book book);

        IReadOnlyList<Book> LoadBookList();
        IReadOnlyList<Book> LoadSortedBookList();

        IReadOnlyList<Book> SearchByTitle(string input);
    }
}