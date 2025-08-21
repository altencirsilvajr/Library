using Microsoft.AspNetCore.Mvc;
using Library.Classes;
using Library.Communication.Requests;
using Library.Communication.Responses;

namespace Library.Controllers;

public class Books : ApiBase
{
    private static readonly List<Book> _books = new List<Book>();

    private static int _nextId;

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] int id)
    {
        var book = _books.Find(value => value.Id == id);

        if (book == null)
        {
            return NotFound($"Livro com ID {id} não foi encontrado.");
        }

        return Ok(book);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(_books);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterBookJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult Post([FromBody] RequestRegisterBookJson request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Título é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(request.Author))
        {
            return BadRequest("Autor é obrigatório.");
        }   
        var newBook = new Book
        {
            Id = _nextId++,
            Title = request.Title,
            Author = request.Author,
            Genre = request.Genre,
            Price = request.Price,
            Stock = request.Stock
        };

        _books.Add(newBook);

        var response = new ResponseRegisterBookJson
        {
            Id = newBook.Id,
            Author = newBook.Author,
            Genre = newBook.Genre,
            Title = newBook.Title,
            Price = newBook.Price,
            Stock = newBook.Stock
        };   

        return Created($"/{newBook.Id}", response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(Book),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Put(
        [FromRoute] int id,
        [FromBody] RequestUpdateBookJson request
    )
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Título é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(request.Author))
        {
            return BadRequest("Autor é obrigatório.");
        }
        var editedBook = _books.FirstOrDefault(b => b.Id == id);

        if (editedBook == null)
        {
            return NotFound($"Livro com ID {id} não foi encontrado.");
        }
        
        editedBook.Title = request.Title;
        editedBook.Author = request.Author;
        editedBook.Genre = request.Genre;
        editedBook.Price = request.Price;
        editedBook.Stock = request.Stock;
        
        return Ok(editedBook);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(typeof(string),StatusCodes.Status200OK)]   
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromRoute] int id)
    {
        var bookToRemove = _books.Find(value => value.Id == id);

        if (bookToRemove == null)
        {
            return NotFound($"Livro com ID {id} não foi encontrado.");
        }

        _books.Remove(bookToRemove);

        return Ok($"Livro removido com id: {id}, foi removido com sucesso.");
    }
}