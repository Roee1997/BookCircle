using finalProject.DAL;
using System.Data;

namespace finalProject.BL
{
    public class bookRating
    {
        private int bookId;
        private int userId;
        private int rating;

        public bookRating(int bookId, int userId, int rating)
        {
            this.BookId = bookId;
            this.UserId = userId;
            this.Rating = rating;
        }

        public int BookId { get => bookId; set => bookId = value; }
        public int UserId { get => userId; set => userId = value; }
        public int Rating { get => rating; set => rating = value; }


        public bookRating() { }
        public bool AddOrUpdateBookRating(int bookId, int userId, int rating)
        {
            DBservices dbs = new DBservices(); 
            return dbs.AddOrUpdateBookRating(bookId, userId, rating); 
        }

        public double GetBookRating(int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetBookRating(bookId);
        }

        public List<Dictionary<string, object>> GetTopRatedBooks()
        {
            DBservices dbs = new DBservices();
            return dbs.GetTopRatedBooks();
        }
    }
}
