using BookLibrary.Models;
using System.Xml.Serialization;

namespace BookLibrary.Interfaces
{
    public interface IBookStorage
    {
        List<Book> Load(string path);
        
        void Save(string path, IEnumerable<Book> books);
    }
}