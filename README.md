# BookLibrary
Book Library is a .Net (C#) library with No UI and covered with unit tests. 
It allows to create, view and edit a list of books where each book has a title, an author, and number of pages. 

## Features
- Load a list of books from an XML-file;
- Add a new book to the list;
- Sort the list in alphabetical order by author first. Then for each author sort it in alphabetical order by title;
- Book search by a part of its title (basic, not fuzzy);
- Save the list of books into an XML-file.
- Unit tests

## Usage Example
```csharp
using BookLibrary.Models;
using BookLibrary.Services;
using BookLibrary.Storage;

var storage = new XmlBookStorage();

var library = new BookLibraryService(storage);

library.LoadFromXml("books.xml");

library.AddBook(new Book
{
    Title = "The Fountainhead",
    Author = "Ayn Rand",
    Pages = 753
});

var allBooks = library.LoadBookList();

var searchResult = library.SearchByTitle("Fountain");

var sortedBooks = library.LoadSortedBookList();

library.SaveToXml("books.xml");
```

## Running Tests
```bash
dotnet test
```

## Build
```bash
dotnet build
```

## Release

The project can also be packaged as a NuGet library.

Build package:

```bash
dotnet pack -c Release
```

The generated `.nupkg` package will be located in:

```text
BookLibrary/bin/Release/
```