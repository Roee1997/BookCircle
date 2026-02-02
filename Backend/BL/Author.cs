using finalProject.DAL;

namespace finalProject.BL
{
    public class Author
    {
        // Private fields
        private int id;
        private string name;
        private string gender;
        private string nationality;
        private string dateOfBirth;

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Nationality { get => nationality; set => nationality = value; }
        public string DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }

        // Constructors

        public Author()
        {
        }

        public Author(int id, string name, string gender, string nationality, string dateOfBirth)
        {
            this.Id = id;
            this.Name = name;
            this.Gender = gender;
            this.Nationality = nationality;
            this.DateOfBirth = dateOfBirth;
        }




        //get all authors
        static public List<Author> read()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllAuthors();
        }

        //insert new author
         public int addNewAuthor()
        {
            DBservices dbs = new DBservices();
            return dbs.insertNewAuthor(this);
        }


        public int updateAuthorsAndBooksTable()
        {
            DBservices dbs = new DBservices();
            return dbs.RebuildAuthorsAndBooks();
        }

        // Function to get books by author ID
        public List<Book> GetBooksByAuthorID(int authorID)
        {
            DBservices dbs = new DBservices();
            return dbs.GetBooksByAuthorIDFromDB(authorID);
        }

        public Dictionary<string, int> GetAuthorAppearanceCount()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAuthorAppearanceCount();
        }

    }
}
