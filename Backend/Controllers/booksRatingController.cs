using finalProject.BL;
using Microsoft.AspNetCore.Mvc;
using System.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace finalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class booksRatingController : ControllerBase
    {
        
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        [HttpGet("getBookRating/{bookId}")]
        public double Get(int bookId)
        {
            bookRating ratingManager = new bookRating();
            return ratingManager.GetBookRating(bookId);
        }

        [HttpGet("GetTopRatedBooks")]
        public List<Dictionary<string, object>> GetTopRatedBooks()
        {
            bookRating ratingManager = new bookRating();
            List<Dictionary<string, object>> topRatedBooks = ratingManager.GetTopRatedBooks();

            return topRatedBooks;
        }

        [HttpPost("rateBook")]
        public bool Post([FromBody] bookRating rating)
        {
            return rating.AddOrUpdateBookRating(rating.BookId, rating.UserId, rating.Rating);
        }
       
    }
}
