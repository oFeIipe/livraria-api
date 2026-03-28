using Livraria.Communication.Requests;
using Livraria.Communication.Responses;
using Livraria.Models;

namespace Livraria.Services;

public class BookService
{
   
    public ResponseCreatedBook ValidateAndCreateBook(RequestCreateBook book, List<Book> booksSet)
    {
        var bookToAdd = CreateBook(book);
        
        booksSet.Add(bookToAdd);

        var response = new ResponseCreatedBook
        {
            Id = bookToAdd.Id,
            Title = book.Title,
        };

        return response;
    }

    public void ValidateAndUpdateBook(Guid id, RequestUpdateBook request, List<Book> books)
    {
        Book bookBeforeUpdate = books.FirstOrDefault(b => b.Id == id) ?? throw new Exception($"Livro com id {id} não encontrado");
        
        bookBeforeUpdate.Title = request.Title;
        bookBeforeUpdate.Author = request.Author;
        bookBeforeUpdate.Genre = request.Genre;
        bookBeforeUpdate.Price = request.Price;
        bookBeforeUpdate.Stock = request.Stock;
        bookBeforeUpdate.UpdatedAt = DateTime.UtcNow.AddHours(-3);
    }

    public Book CreateBook(RequestCreateBook book)
    {
        return new Book
        {
            Id = Guid.NewGuid(),
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Stock = book.Stock,
            Price = book.Price,
            CreatedAt = DateTime.UtcNow.AddHours(-3),
            UpdatedAt = DateTime.UtcNow.AddHours(-3)
        };
    }

}
