using FirstWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private static readonly List<Book> books = [
            new() { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
                new Book { ID = 2, Title = "To Kill a,", Author = "Harper Lee", YearPublished = 1960 },
                new Book { ID = 3, Title = "1984", Author = "George Orwell", YearPublished = 1949 }

         ];
        //private static List<Book> books = new List<Book>
        //{
        //    new() { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
        //    new Book { ID = 2, Title = "To Kill a,", Author = "Harper Lee", YearPublished = 1960 },
        //    new Book { ID = 3, Title = "1984", Author = "George Orwell", YearPublished = 1949 }
        //};

        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id) {

            var book = books.FirstOrDefault(b => b.ID == id);
            if (book == null) return NotFound();

            return Ok(book);

        }

        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
        {
            if (newBook == null) return BadRequest();

            books.Add(newBook);
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.ID }, newBook);

        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(x => x.ID == id);
            if (book == null) return NotFound();

            book.ID = updatedBook.ID;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;
            book.Title = updatedBook.Title;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(x => x.ID == id);
            if (book == null) return NotFound();

            books.Remove(book);
            return NoContent();
           

        }
    }
}
