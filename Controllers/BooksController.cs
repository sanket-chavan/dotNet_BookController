using FirstWebApi.Data;
using FirstWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //private static readonly List<Book> books = [
        //    new() { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
        //        new Book { ID = 2, Title = "To Kill a,", Author = "Harper Lee", YearPublished = 1960 },
        //        new Book { ID = 3, Title = "1984", Author = "George Orwell", YearPublished = 1949 }

        // ];
        ////private static List<Book> books = new List<Book>
        ////{
        ////    new() { ID = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
        ////    new Book { ID = 2, Title = "To Kill a,", Author = "Harper Lee", YearPublished = 1960 },
        ////    new Book { ID = 3, Title = "1984", Author = "George Orwell", YearPublished = 1949 }
        ////};

        private readonly FirstApiContext _context;

        public BooksController(FirstApiContext context)
        {
            _context = context;
        }


       
       

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetBooks()
    {
        var books = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                        .ToListAsync(_context.Books);
        return Ok(books);
    }

    //[HttpGet("{id}")]
    //public ActionResult<Book> GetBookById(int id) {

    //    var book = books.FirstOrDefault(b => b.ID == id);
    //    if (book == null) return NotFound();

    //    return Ok(book);

    //}

    //[HttpPost]
    //public ActionResult<Book> AddBook(Book newBook)
    //{
    //    if (newBook == null) return BadRequest();

    //    books.Add(newBook);
    //    return CreatedAtAction(nameof(GetBookById), new { id = newBook.ID }, newBook);

    //}

    //[HttpPut("{id}")]
    //public IActionResult UpdateBook(int id, Book updatedBook)
    //{
    //    var book = books.FirstOrDefault(x => x.ID == id);
    //    if (book == null) return NotFound();

    //    book.ID = updatedBook.ID;
    //    book.Author = updatedBook.Author;
    //    book.YearPublished = updatedBook.YearPublished;
    //    book.Title = updatedBook.Title;

    //    return NoContent();
    //}

    //[HttpDelete("{id}")]
    //public IActionResult DeleteBook(int id)
    //{
    //    var book = books.FirstOrDefault(x => x.ID == id);
    //    if (book == null) return NotFound();

    //    books.Remove(book);
    //    return NoContent();


    //}
}
}



//without async/await, the code is simpler and easier to read, but it may not perform as well under heavy load or with long-running operations. With async/await, the code can handle more concurrent requests and can be more responsive, but it may be more complex and harder to understand for developers who are not familiar with asynchronous programming.
//In general, it's a good practice to use async/await for I/O-bound operations (like database access or web requests) to improve scalability and responsiveness, while keeping the code as simple as possible.
//In the context of a web API, using async/await can help improve the performance and scalability of the application, especially when dealing with database operations or external API calls. However, if the operations are simple and do not involve I/O-bound tasks, using synchronous code may be sufficient and easier to read. Ultimately, the decision to use async/await should be based on the specific requirements of the application and the complexity of the operations being performed.
//[HttpGet]
//public ActionResult<List<Book>> GetBooks()
//{
//    return Ok(books);
//}

//[HttpGet("{id}")]
//public ActionResult<Book> GetBookById(int id) {

//    var book = books.FirstOrDefault(b => b.ID == id);
//    if (book == null) return NotFound();

//    return Ok(book);

//}

//[HttpPost]
//public ActionResult<Book> AddBook(Book newBook)
//{
//    if (newBook == null) return BadRequest();

//    books.Add(newBook);
//    return CreatedAtAction(nameof(GetBookById), new { id = newBook.ID }, newBook);

//}

//[HttpPut("{id}")]
//public IActionResult UpdateBook(int id, Book updatedBook)
//{
//    var book = books.FirstOrDefault(x => x.ID == id);
//    if (book == null) return NotFound();

//    book.ID = updatedBook.ID;
//    book.Author = updatedBook.Author;
//    book.YearPublished = updatedBook.YearPublished;
//    book.Title = updatedBook.Title;

//    return NoContent();
//}

//[HttpDelete("{id}")]
//public IActionResult DeleteBook(int id)
//{
//    var book = books.FirstOrDefault(x => x.ID == id);
//    if (book == null) return NotFound();

//    books.Remove(book);
//    return NoContent();


//}
