using finalProject.BL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace finalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {

        [HttpGet]
        public List<Author> Get()
        {

            return Author.read();
        }

        [HttpGet("GetAuthorAppearanceCount")]
        public Dictionary<string, int> GetAuthorAppearanceCount()
        {
            Author authors = new Author();
            return authors.GetAuthorAppearanceCount();
        }

        [HttpGet("GetBooksByAuthor/{authorID}")]
        public List<Book> GetBooksByAuthorController(int authorID)
        {
            Author authors = new Author();
            return authors.GetBooksByAuthorID(authorID);
        }


        [HttpPost("insertNewAuthor")]
        public int Post([FromBody] Author a)
        {
            return a.addNewAuthor();
        }

        [HttpPost("updateAuthorsAndBooksTable")]
        public int updateAuthorsAndBooksTableController()
        {
            Author a = new Author();
            return a.updateAuthorsAndBooksTable();
        }

    }
}
