using BookLibrary.Models;

namespace BookLibrary.Validators
{
    internal class CommonValidators
    {
        /// <summary> Path Validators </summary>
        public static void EmptyPathValidator(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Path is empty.", nameof(path));
            }
        }

        public static void NoFileValidator(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("XML file was not found.", path);
            }
        }

        /// <summary> Input Validators </summary>
        public static void EmptySearchInputValidator(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Search string cannot be empty.", nameof(input));
            }
        }

        /// <summary> Book Validators </summary>
        public static void InvalidBookValidator(Book? book)
        {
            if (book is null)
            {
                throw new ArgumentNullException(nameof(book));
            }

            if (string.IsNullOrWhiteSpace(book.Title))
            {
                throw new ArgumentException("Book title is required.", nameof(book));
            }

            if (string.IsNullOrWhiteSpace(book.Author))
            {
                throw new ArgumentException("Book author is required.", nameof(book));
            }

            if (book.Pages <= 0)
            {
                throw new ArgumentException("Book pages number should be greater than zero.", nameof(book));
            }
        }
    }
}