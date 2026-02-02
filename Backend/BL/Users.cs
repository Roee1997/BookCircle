using finalProject.DAL;
using System.Net;

namespace finalProject.BL
{
    public class Users
    {
        int id;
        string name;
        string email;
        string password;
        bool isAdmin = false;
        bool isActive = true;

        public Users(int id, string name, string email, string password, bool isAdmin, bool isActive)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            IsAdmin = isAdmin;
            IsActive = isActive;
        }

        public Users() { }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public bool IsAdmin { get => isAdmin; set => isAdmin = value; }
        public bool IsActive { get => isActive; set => isActive = value; }

        public static int addBookToWishList(Book book, Users user)
        {
            DBservices dbs = new DBservices();
            return dbs.AddBookToUserWishList(user.id, book.Id);
        }  
        public List<Book> GetWishListBooksIDforUser(int userID)
        {
            DBservices dbs = new DBservices();
            return dbs.GetWishListBooksIDfromDB(userID);
        }
        public Users getUserDetails(string email, string password)
        {
            DBservices dbs = new DBservices();
            return dbs.ValidateUserLogin(this.email, this.password);
        }

        public Users register()
        {

            DBservices dbs = new DBservices();
            return dbs.RegisterUser(this);
        }

        public static bool GetUserHaveReadStatus(int userId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetHaveReadStatus(userId, bookId);
        }

        public static int UpdateUserHaveReadStatus(int userId, int bookId, bool currentStatus)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdateHaveReadStatus(userId, bookId, currentStatus);
        }


        public int DeleteBookFromWishlist(int userId, int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.deleteBookFromWishList(userId, bookId);
        }

        public List<Dictionary<string, object>> GetUsersLibraryBooks()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllUsersBooksFromLibrary();
        }

        public List<Users> getAllUsers()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllUsers();
        }

    }
}
