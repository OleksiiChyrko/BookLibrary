using BookLibrary.Interfaces;
using BookLibrary.Models;
using BookLibrary.Services;
using Moq;

namespace BookLibrary.Tests.Services
{
    public class BookLibraryServiceTests
    {
        private static BookLibraryService CreateService()
        {
            var storageMock = new Mock<IBookStorage>();

            return new BookLibraryService(storageMock.Object);
        }

        [Fact]
        public void AddBook_ShouldAddBook_WhenBookIsValid()
        {
            var service = CreateService();

            var book = new Book
            {
                Title = "The Fountainhead",
                Author = "Ayn Rand",
                Pages = 753
            };

            service.AddBook(book);

            var books = service.LoadBookList();

            Assert.Single(books);
            Assert.Equal("The Fountainhead", books[0].Title);
            Assert.Equal("Ayn Rand", books[0].Author);
            Assert.Equal(753, books[0].Pages);
        }

        [Fact]
        public void AddBook_ShouldThrow_WhenBookIsNull()
        {
            var service = CreateService();

            Assert.Throws<ArgumentNullException>(() => service.AddBook(null!));
        }

        [Fact]
        public void AddBook_ShouldThrow_WhenTitleIsEmpty()
        {
            var service = CreateService();

            var book = new Book
            {
                Title = "",
                Author = "Ayn Rand",
                Pages = 753
            };

            Assert.Throws<ArgumentException>(() => service.AddBook(book));
        }

        [Fact]
        public void AddBook_ShouldThrow_WhenAuthorIsEmpty()
        {
            var service = CreateService();

            var book = new Book
            {
                Title = "The Fountainhead",
                Author = "",
                Pages = 753
            };

            Assert.Throws<ArgumentException>(() => service.AddBook(book));
        }

        [Fact]
        public void AddBook_ShouldThrow_WhenPagesAreInvalid()
        {
            var service = CreateService();

            var book = new Book
            {
                Title = "The Fountainhead",
                Author = "Ayn Rand",
                Pages = 0
            };

            Assert.Throws<ArgumentException>(() => service.AddBook(book));
        }

        [Fact]
        public void AddBook_ShouldThrow_WhenBookAlreadyExists()
        {
            var service = CreateService();

            var book = new Book
            {
                Title = "The Fountainhead",
                Author = "Ayn Rand",
                Pages = 753
            };

            service.AddBook(book);

            Assert.Throws<InvalidOperationException>(() => service.AddBook(book));
        }

        [Fact]
        public void SearchByTitle_ShouldReturnMatchingBooks_WhenTitlePartExists()
        {
            var service = CreateService();

            service.AddBook(new Book { Title = "The Fountainhead", Author = "Ayn Rand", Pages = 753 });
            service.AddBook(new Book { Title = "On the road", Author = "Jack Kerouac", Pages = 320 });

            var result = service.SearchByTitle("Fountain");

            Assert.Single(result);
            Assert.Equal("The Fountainhead", result[0].Title);
        }

        [Fact]
        public void SearchByTitle_ShouldThrow_WhenInputIsEmpty()
        {
            var service = CreateService();

            Assert.Throws<ArgumentException>(() => service.SearchByTitle(""));
        }

        [Fact]
        public void LoadSortedBookList_ShouldSortByAuthorThenTitle()
        {
            var service = CreateService();

            service.AddBook(new Book { Title = "Book B", Author = "Author B", Pages = 100 });
            service.AddBook(new Book { Title = "Book C", Author = "Author A", Pages = 100 });
            service.AddBook(new Book { Title = "Book A", Author = "Author A", Pages = 100 });

            var result = service.LoadSortedBookList();

            Assert.Equal("Book A", result[0].Title);
            Assert.Equal("Book C", result[1].Title);
            Assert.Equal("Book B", result[2].Title);
        }

        [Fact]
        public void LoadFromXml_ShouldLoadBooksFromStorage()
        {
            var storageMock = new Mock<IBookStorage>();

            storageMock
                .Setup(s => s.Load("books.xml"))
                .Returns(new List<Book>
                {
            new Book
            {
                Title = "The Fountainhead",
                Author = "Ayn Rand",
                Pages = 753
            }
                });

            var service = new BookLibraryService(storageMock.Object);

            service.LoadFromXml("books.xml");

            var books = service.LoadBookList();

            Assert.Single(books);
            Assert.Equal("The Fountainhead", books[0].Title);
        }

        [Fact]
        public void SaveToXml_ShouldSaveCurrentBooksToStorage()
        {
            var storageMock = new Mock<IBookStorage>();

            var service = new BookLibraryService(storageMock.Object);

            service.AddBook(new Book
            {
                Title = "The Fountainhead",
                Author = "Ayn Rand",
                Pages = 753
            });

            service.SaveToXml("books.xml");

            storageMock.Verify(
                s => s.Save(
                    "books.xml",
                    It.Is<IEnumerable<Book>>(books =>
                        books.Count() == 1 &&
                        books.First().Title == "The Fountainhead")),
                Times.Once);
        }
    }
}