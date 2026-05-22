using System.Xml.Serialization;
using BookLibrary.Interfaces;
using BookLibrary.Models;
using BookLibrary.Validators;

namespace BookLibrary.Storage
{
    public class XmlBookStorage : IBookStorage
    {
        public List<Book> Load(string path)
        {
            CommonValidators.EmptyPathValidator(path);
            CommonValidators.NoFileValidator(path);

            var serializer = new XmlSerializer(typeof(List<Book>));

            using var stream = File.OpenRead(path);

            return serializer.Deserialize(stream) as List<Book> ?? [];
        }

        public void Save(string path, IEnumerable<Book> books)
        {
            CommonValidators.EmptyPathValidator(path);

            var serializer = new XmlSerializer(typeof(List<Book>));

            using var stream = File.Create(path);

            serializer.Serialize(stream, books.ToList());
        }
    }
}