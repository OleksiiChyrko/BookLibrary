using BookLibrary.Models;
using BookLibrary.Interfaces;
using BookLibrary.Validators;

namespace BookLibrary.Services
{
    public class BookLibraryService : IBookLibraryService
    {
        private readonly IBookStorage _storage;
        private readonly List<Book> _books = [];

        public BookLibraryService(IBookStorage storage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        public void LoadFromXml(string path)
        {
            var loadedBooks = _storage.Load(path);

            _books.Clear();

            foreach (var book in loadedBooks)
            {
                AddBook(book);
            }
        }

        public void SaveToXml(string path)
        {
            _storage.Save(path, _books);
        }
        public void AddBook(Book book)
        {
            CommonValidators.InvalidBookValidator(book);
            DuplicateBook(book);

            _books.Add(book);
        }

        public IReadOnlyList<Book> LoadBookList()
        {
            return _books.AsReadOnly();
        }
        public IReadOnlyList<Book> LoadSortedBookList()
        {
            return _books.OrderBy(b => b.Author).ThenBy(b => b.Title).ToList().AsReadOnly();
        }

        public IReadOnlyList<Book> SearchByTitle(string input)
        {
            CommonValidators.EmptySearchInputValidator(input);

            return _books.Where(b => b.Title.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList().AsReadOnly();
        }

        private void DuplicateBook(Book book)
        {
            if (_books.Any(b => string.Equals(b.Title, book.Title, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(b.Author, book.Author, StringComparison.OrdinalIgnoreCase) && b.Pages == book.Pages))
            {
                throw new InvalidOperationException("This book is already added to thr library.");
            }
        }
    }
}