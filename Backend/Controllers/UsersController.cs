using finalProject.BL;
using finalProject.DAL;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace finalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet("getAllUsers")]
        public List<Users> GetAllUsers()
        {
            Users u = new Users();
            return u.getAllUsers();
        }

        // Fetch books in wish list
        [HttpGet("GetBooksWishList/{userId}")]
        public List<Book> GetBooksWishList(int userId)
        {
            Users users = new Users();
            return users.GetWishListBooksIDforUser(userId);
        }

        [HttpGet("getAllUsersBooksFromLibrary")]
        public List<Dictionary<string, object>> GetUsersBooksFromLibrary()
        {
            Users u = new Users();
            return u.GetUsersLibraryBooks();
        }

        // Get haveRead status for specific user id and book id
        [HttpGet("HasUserReadBook/{userId}/{bookId}")]
        public bool HasUserReadBook(int userId, int bookId)
        {
            Users users = new Users();
            return Users.GetUserHaveReadStatus(userId, bookId);
        }

        [HttpPost("PostToMyWishList/{userId}/{bookId}")]
        public int PostToMyWishList(int userId, int bookId)
        {
            Users user = new Users { Id = userId }; // Create a user object with the provided userId
            Book book = new Book { Id = bookId }; // Create a book object with the provided courseId

            int result = Users.addBookToWishList(book, user);
            if (result == 1) { return 1; }
            else { return 0; }
        }

        [HttpPost("login")]
        public Users Login([FromBody] Users u)
        {
            return u.getUserDetails(u.Email, u.Password);

        }

        [HttpPost("register")]
        public Users Post([FromBody] Users u)
        {
            return u.register();
        }

        [HttpPut("UpdateHaveReadStatus/{userId}/{bookId}/{currentStatus}")]
        public int UpdateHaveReadStatus(int userId, int bookId, bool currentStatus)
        {
            Users users = new Users();
            return Users.UpdateUserHaveReadStatus(userId, bookId, currentStatus);
        }

        [HttpDelete("DeleteBookFromWishlist/{userId}/{bookId}")]
        public int RemoveBookFromWishlist(int userId, int bookId)
        {
            Users users = new Users();
            return users.DeleteBookFromWishlist(userId, bookId);
        }
    }
}
