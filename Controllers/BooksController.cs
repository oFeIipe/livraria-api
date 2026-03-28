using Livraria.Communication.Requests;
using Livraria.Communication.Responses;
using Livraria.Models;
using Livraria.Services;
using Microsoft.AspNetCore.Mvc;

namespace Livraria.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly List<Book> _books;
    private readonly BookService _bookService;

    List<string> generosValidos = new List<string>
    {
        "Fantasia", "Ficção Científica", "Terror", "Suspense", "Romance", "Drama", "Distopia", "Aventura", "Biografia", "Autoajuda"
    };

    public BooksController(BookService bookService, List<Book> books)
    {
        _bookService = bookService;
        _books = books;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult GetBooks([FromQuery]string? title, [FromQuery] string? author, string? genre)
    {
        var response = _books.Where(b => (string.IsNullOrEmpty(title) || b.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                && (string.IsNullOrEmpty(author) || b.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
                && (string.IsNullOrEmpty(genre) || b.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        return Ok(response);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult GetBookById([FromRoute] Guid? id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);

        if(book == null)
        {
            return NotFound("Livro não encontrado");
        }

        return Ok(book);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseCreatedBook), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult CreateBook([FromBody] RequestCreateBook request)
    {
        if (request == null)
        {
            return BadRequest("Livro não pode ser nulo");
        }

        if (_books.Any(b => b.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)
            && b.Author.Equals(request.Author, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict();
        }

        if (!generosValidos.Contains(request.Genre))
        {
            return BadRequest($"Genêro {request.Genre} é inválido, Generos válidos {String.Join(", ", generosValidos).ToString()}");
        }

        var response = _bookService.ValidateAndCreateBook(request, _books);

        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseCreatedBook), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult UpdateBook([FromRoute] Guid id, [FromBody] RequestUpdateBook request)
    {
        if (request == null)
        {
            return BadRequest("Formato inválido");
        }
        if(_books.All(b => b.Id != id))
        {
            return NotFound("Livro não encontrado");
        }
        if (!generosValidos.Contains(request.Genre))
        {
            return BadRequest($"Genêro {request.Genre} é inválido, Generos válidos {String.Join(", ", generosValidos).ToString()}");
        }

        _bookService.ValidateAndUpdateBook(id, request, _books);

        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult DeleteBook([FromRoute] Guid id)
    {
        if(_books.All(b => b.Id != id))
        {
            return NotFound("Livro não encontrado");
        }
        _books.RemoveAll(b => b.Id == id);
        return NoContent();
    }
}