using finalProject.DAL;
using System.Linq.Expressions;

namespace finalProject.BL
{
    public class Book
    {
        int id;
        string title;
        string publisher;
        string authors;
        string publishDate;
        string description;
        string imageReference;
        string categories;
        string language;
        int pageCount;
        int price;
        bool isEbook;
        bool isActive;
        //bool haveRead;

        public Book() { }

        public Book(int id, string title, string publisher, string authors, string publishDate, string description, string imageReference, string categories, string language, int pageCount, int price, bool isEbook, bool isActive, bool haveRead)
        {
            Id = id;
            Title = title;
            Publisher = publisher;
            Authors = authors;
            PublishDate = publishDate;
            Description = description;
            ImageReference = imageReference;
            Categories = categories;
            Language = language;
            PageCount = pageCount;
            Price = price;
            IsEbook = isEbook;
            IsActive = isActive;
            //HaveRead = haveRead;
        }

        public int Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Publisher { get => publisher; set => publisher = value; }
        public string Authors { get => authors; set => authors = value; }
        public string PublishDate { get => publishDate; set => publishDate = value; }
        public string Description { get => description; set => description = value; }
        public string ImageReference { get => imageReference; set => imageReference = value; }
        public string Categories { get => categories; set => categories = value; }
        public string Language { get => language; set => language = value; }
        public int PageCount { get => pageCount; set => pageCount = value; }
        public int Price { get => price; set => price = value; }
        public bool IsEbook { get => isEbook; set => isEbook = value; }
        public bool IsActive { get => isActive; set => isActive = value; }
        //public bool HaveRead { get => haveRead; set => haveRead = value; }


        //return all books.
        static public List<Book> read()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllBooks();
        }

        //get book by id
        static public Book getSpecificBook(int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.getBookbyID(bookId);
        }

        //update book
        public int UpdateBook1(int id)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdateBook(id, this);
        }

        public int insertNewBook() 
        {
            DBservices dbs = new DBservices();
            return dbs.addNewBook(this);
        }

        public List<Book> getAllReadBooksByUsers(int userID)
        {

            DBservices dbs = new DBservices();
            return dbs.GetAllUsersBooks(userID);
        }

        public int UpdateIsBookAvailable(int bookId)
        {
            DBservices dbs = new DBservices();
            return dbs.UpdateIsBookAvailable(bookId);
        }

        public string getBookDescription(int bookID)
        {
            DBservices dbs = new DBservices();
            return dbs.GetBookDescriptionById(bookID);
        }
    }

    
}
