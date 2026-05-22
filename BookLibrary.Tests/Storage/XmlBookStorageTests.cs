using BookLibrary.Models;
using BookLibrary.Storage;

namespace BookLibrary.Tests.Storage
{
    public class XmlBookStorageTests
    {
        [Fact]
        public void Save_ShouldCreateXmlFile_WithBooks()
        {
            var storage = new XmlBookStorage();
            var path = Path.GetTempFileName();

            var books = new List<Book>
            {
                new Book
                {
                    Title = "The Fountainhead",
                    Author = "Ayn Rand",
                    Pages = 753
                }
            };

            storage.Save(path, books);

            Assert.True(File.Exists(path));

            var content = File.ReadAllText(path);

            Assert.Contains("The Fountainhead", content);
            Assert.Contains("Ayn Rand", content);

            File.Delete(path);
        }

        [Fact]
        public void Load_ShouldReadBooksFromXmlFile()
        {
            var storage = new XmlBookStorage();
            var path = Path.GetTempFileName();

            var books = new List<Book>
            {
                new Book
                {
                    Title = "The Fountainhead",
                    Author = "Ayn Rand",
                    Pages = 753
                }
            };

            storage.Save(path, books);

            var result = storage.Load(path);

            Assert.Single(result);
            Assert.Equal("The Fountainhead", result[0].Title);
            Assert.Equal("Ayn Rand", result[0].Author);
            Assert.Equal(753, result[0].Pages);

            File.Delete(path);
        }

        [Fact]
        public void Load_ShouldThrow_WhenFileDoesNotExist()
        {
            var storage = new XmlBookStorage();

            Assert.Throws<FileNotFoundException>(() => storage.Load("FileSoesNotExist.xml"));
        }

        [Fact]
        public void Save_ShouldThrow_WhenPathIsEmpty()
        {
            var storage = new XmlBookStorage();

            Assert.Throws<ArgumentException>(() => storage.Save("", new List<Book>()));
        }

        [Fact]
        public void Save_ShouldThrow_WhenBooksAreNull()
        {
            var storage = new XmlBookStorage();

            Assert.Throws<ArgumentNullException>(() => storage.Save("books.xml", null!));
        }
    }
}