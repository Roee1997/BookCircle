using finalProject.BL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace finalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet]
        public List<Book> Get()
        {

            return Book.read();
        }

        [HttpGet("GetBookByID{bookID}")]
        public Book ReadBook(int bookID)
        {
            return Book.getSpecificBook(bookID);
        }

        [HttpGet("GetAllBooksDescription{BookID}")]
        public string GetBookDescription(int BookID)
        {
            Book book = new Book();
            return book.getBookDescription(BookID);
        }

        [HttpGet("GetAllBooksThatUsersRead{userID}")]
        public List<Book> GetAllBooksThatUsersRead(int userID)
        {
            Book book = new Book();
            return book.getAllReadBooksByUsers(userID);
        }

        [HttpPost("insertNewBook")]
        public int Post([FromBody] Book b)
        {
            return b.insertNewBook();
        }

        [HttpPut("{id}")]
        public int Put(int id, [FromBody] Book b)
        {
            return b.UpdateBook1(id);
        }

        [HttpPut("UpdateIsBookAvailable/{bookId}")]
        public int UpdateIsBookAvailable(int bookId)
        {
            Book book = new Book();
            return book.UpdateIsBookAvailable(bookId);
        }
    }
}
