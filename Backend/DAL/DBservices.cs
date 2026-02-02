using finalProject.BL;
using System.Data;
using System.Data.SqlClient;

namespace finalProject.DAL
{
    public class DBservices
    {
        //--------------------------------------------------------------------------------------------------
        // This method creates a connection to the database according to the connectionString name in the web.config 
        //--------------------------------------------------------------------------------------------------
        public SqlConnection connect(String conString)
        {

            // read the connection string from the configuration file
            IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json").Build();
            string cStr = configuration.GetConnectionString("myProjDB");
            SqlConnection con = new SqlConnection(cStr);
            con.Open();
            return con;
        }


        //Get all books
        public List<Book> GetAllBooks()
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureGetAllBooks("SP_GetAllBooks", con); // create the command

            List<Book> Books = new List<Book>();



            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                //int numEffected = cmd.ExecuteNonQuery(); // execute the command
                //return numEffected;
                while (dataReader.Read())
                {
                    Book b = new Book();
                    b.Id = Convert.ToInt32(dataReader["ID"]);
                    b.Title = dataReader["Title"].ToString();
                    b.Authors = dataReader["Authors"].ToString();
                    b.Publisher = dataReader["Publisher"].ToString();
                    b.PublishDate = dataReader["PublishedDate"].ToString();
                    b.Description = dataReader["Description"].ToString();
                    b.ImageReference = dataReader["Thumbnail"].ToString();
                    b.Categories = dataReader["Categories"].ToString();
                    b.Language = dataReader["Language"].ToString();
                    b.PageCount = Convert.ToInt32(dataReader["PageCount"]);
                    b.Price = Convert.ToInt32(dataReader["Price"]);
                    b.IsEbook = Convert.ToBoolean(dataReader["IsEbook"]);
                    b.IsActive = Convert.ToBoolean(dataReader["isActive"]);

                    Books.Add(b);
                }
                return Books;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }

        //get all books SP
        private SqlCommand CreateCommandWithStoredProcedureGetAllBooks(String spName, SqlConnection con)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text



            return cmd;
        }

        //get all authors
        public List<Author> GetAllAuthors()
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureGetAllAuthors("SP_GetAllAuthors", con);             // create the command

            List<Author> Authors = new List<Author>();



            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                //int numEffected = cmd.ExecuteNonQuery(); // execute the command
                //return numEffected;
                while (dataReader.Read())
                {
                    Author A = new Author();
                    A.Id = Convert.ToInt32(dataReader["authorID"]);
                    A.Name = dataReader["AuthorName"].ToString();
                    A.Gender = dataReader["Gender"].ToString();
                    A.Nationality = dataReader["Nationality"].ToString();
                    A.DateOfBirth = dataReader["DateOfBirth"].ToString();


                    Authors.Add(A);
                }
                return Authors;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }

        //get all authors sp
        private SqlCommand CreateCommandWithStoredProcedureGetAllAuthors(String spName, SqlConnection con)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text



            return cmd;
        }

        //Add book to user wishlist list
        public int AddBookToUserWishList(int userId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureAddBookToUserWishList("SP_InsertBookToWishList", con, userId, bookId);

            try
            {
                int numEffected = cmd.ExecuteNonQuery(); // execute the command
                return numEffected; // return the number of rows affected
            }
            catch (SqlException ex)
            {
                // handle the specific SQL error
                if (ex.Number == 50000) // assuming 50000 is the error number for RAISERROR
                {
                    Console.WriteLine(ex.Message); // log the custom error message
                    return 0; // return 0 to indicate failure
                }
                else
                {
                    // handle other SQL exceptions
                    throw (ex);
                }
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        //Add book to user wishlist list SP
        private SqlCommand CreateCommandWithStoredProcedureAddBookToUserWishList(string spName, SqlConnection con, int userId, int bookId)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandTimeout = 10; // set the command timeout
            cmd.CommandType = CommandType.StoredProcedure; // set the command type to stored procedure

            // Add parameters
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@bookId", bookId);

            return cmd;
        }


        //get book by id
        public Book getBookbyID(int bookID)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGetBookByid("SP_GetBookById", con, bookID);
            Book b = new Book();
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    b.Id = Convert.ToInt32(reader["ID"]);
                    b.Title = reader["Title"].ToString();
                    b.Authors = reader["Authors"].ToString();
                    b.Publisher = reader["Publisher"].ToString();
                    b.PublishDate = reader["PublishedDate"].ToString();
                    b.Description = reader["Description"].ToString();
                    b.ImageReference = reader["Thumbnail"].ToString();
                    b.Categories = reader["Categories"].ToString();
                    b.Language = reader["Language"].ToString();
                    b.PageCount = Convert.ToInt32(reader["PageCount"]);
                    b.Price = Convert.ToInt32(reader["Price"]);
                    b.IsEbook = Convert.ToBoolean(reader["IsEbook"]);
                    b.IsActive = Convert.ToBoolean(reader["isActive"]);


                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
            return b;
        }

        //get book by id SP
        private SqlCommand CreateCommandWithStoredProcedureGetBookByid(string spName, SqlConnection con, int bookID)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandTimeout = 10; // set the command timeout
            cmd.CommandType = CommandType.StoredProcedure; // set the command type to stored procedure

            // Add parameters
            cmd.Parameters.AddWithValue("@bookId", bookID);


            return cmd;
        }

        //Validate user login
        public Users ValidateUserLogin(string email, string password)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureValidateUserLogin("SP_UserLoginValidation", con, email, password);

            try
            {

                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                Users user = null; // Initialize user as null
                if (dataReader.Read())
                {
                    user = new Users
                    {
                        Id = Convert.ToInt32(dataReader["id"]),
                        Name = dataReader["name"].ToString(),
                        Email = dataReader["email"].ToString(),
                        Password = dataReader["password"].ToString(),
                        IsAdmin = Convert.ToBoolean(dataReader["isAdmin"]),
                        IsActive = Convert.ToBoolean(dataReader["isActive"])
                    };
                }

                return user;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        //Validate user login SP
        private SqlCommand CreateCommandWithStoredProcedureValidateUserLogin(string spName, SqlConnection con, string email, string password)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandTimeout = 10; // set the command timeout
            cmd.CommandType = CommandType.StoredProcedure; // set the command type to stored procedure

            // Add parameters
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            return cmd;
        }

        //Register new user
        public Users RegisterUser(Users user)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureRegisterUser("SP_UserRegister", con, user);

            try
            {
                int numEffected = cmd.ExecuteNonQuery(); // execute the command
                if (numEffected > 0)
                    return ValidateUserLogin(user.Email, user.Password);
                return null;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        //register new user SP
        private SqlCommand CreateCommandWithStoredProcedureRegisterUser(string spName, SqlConnection con, Users user)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandTimeout = 10; // set the command timeout
            cmd.CommandType = CommandType.StoredProcedure; // set the command type to stored procedure

            // Add parameters
            cmd.Parameters.AddWithValue("@id", user.Id);
            cmd.Parameters.AddWithValue("@name", user.Name);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@password", user.Password);
            cmd.Parameters.AddWithValue("@isAdmin", user.IsAdmin);
            cmd.Parameters.AddWithValue("@isActive", user.IsActive);

            return cmd;
        }

        //Get user wish list books
        public List<Book> GetWishListBooksIDfromDB(int userID)
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureGetWishListBooksID("SP_GetWishListBooksID", con, userID);             // create the command

            List<Book> Books = new List<Book>();



            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                //int numEffected = cmd.ExecuteNonQuery(); // execute the command
                //return numEffected;
                while (dataReader.Read())
                {
                    Book b = new Book();
                    b.Id = Convert.ToInt32(dataReader["ID"]);
                    b.Title = dataReader["Title"].ToString();
                    b.Authors = dataReader["Authors"].ToString();
                    b.Publisher = dataReader["Publisher"].ToString();
                    b.PublishDate = dataReader["PublishedDate"].ToString();
                    b.Description = dataReader["Description"].ToString();
                    b.ImageReference = dataReader["Thumbnail"].ToString();
                    b.Categories = dataReader["Categories"].ToString();
                    b.Language = dataReader["Language"].ToString();
                    b.PageCount = Convert.ToInt32(dataReader["PageCount"]);
                    b.Price = Convert.ToInt32(dataReader["Price"]);
                    b.IsEbook = Convert.ToBoolean(dataReader["IsEbook"]);
                    b.IsActive = Convert.ToBoolean(dataReader["isActive"]);



                    Books.Add(b);
                }
                return Books;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }

        //get user wish list books SP
        private SqlCommand CreateCommandWithStoredProcedureGetWishListBooksID(String spName, SqlConnection con, int userID)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            cmd.Parameters.AddWithValue("@UserId", userID);

            return cmd;
        }


        //Update book
        public int UpdateBook(int id, Book b)
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureUpdatebook("SP_UpdateBookById", con, id, b);             // create the command

            try
            {
                int numEffected = cmd.ExecuteNonQuery(); // execute the command
                return numEffected;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }
        //Update book sp
        private SqlCommand CreateCommandWithStoredProcedureUpdatebook(String spName, SqlConnection con, int id, Book b)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text


            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@title", b.Title);
            cmd.Parameters.AddWithValue("@publisher", b.Publisher);
            cmd.Parameters.AddWithValue("@publishedDate", b.PublishDate);
            cmd.Parameters.AddWithValue("@authors", b.Authors);
            cmd.Parameters.AddWithValue("@description", b.Description);
            cmd.Parameters.AddWithValue("@Thumbnail", b.ImageReference);
            cmd.Parameters.AddWithValue("@categories", b.Categories);
            cmd.Parameters.AddWithValue("@language", b.Language);
            cmd.Parameters.AddWithValue("@pageCount", b.PageCount);
            cmd.Parameters.AddWithValue("@price", b.Price);
            cmd.Parameters.AddWithValue("@isEbook", b.IsEbook);
            cmd.Parameters.AddWithValue("@isActive", b.IsActive);

            return cmd;
        }

        //insert new book
        public int addNewBook(Book b)
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureInsertNewBook("SP_InsertNewBook", con, b);             // create the command

            try
            {
                int numEffected = cmd.ExecuteNonQuery(); // execute the command
                return numEffected;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }


        //insert new book SP
        private SqlCommand CreateCommandWithStoredProcedureInsertNewBook(String spName, SqlConnection con, Book b)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            //cmd.Parameters.AddWithValue("@id", b.Id);

            cmd.Parameters.AddWithValue("@title", b.Title);

            cmd.Parameters.AddWithValue("@Publisher", b.Publisher);

            cmd.Parameters.AddWithValue("@Authors", b.Authors);

            cmd.Parameters.AddWithValue("@PublishedDate", b.PublishDate);

            cmd.Parameters.AddWithValue("@Description", b.Description);

            cmd.Parameters.AddWithValue("@Thumbnail", b.ImageReference);

            cmd.Parameters.AddWithValue("@Categories", b.Categories);

            cmd.Parameters.AddWithValue("@Language", b.Language);

            cmd.Parameters.AddWithValue("@PageCount", b.PageCount);

            cmd.Parameters.AddWithValue("@price", b.Price);

            cmd.Parameters.AddWithValue("@IsEbook", b.IsEbook);

            cmd.Parameters.AddWithValue("@isActive", b.IsActive);

            return cmd;
        }


        //insert new author
        public int insertNewAuthor(Author a)
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureInsertNewAuthor("SP_InsertNewAuthor", con, a);             // create the command

            try
            {
                SqlParameter returnValue = new SqlParameter();
                returnValue.Direction = System.Data.ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                cmd.ExecuteNonQuery(); // execute the command

                // Safely get the return value from the stored procedure
                int result = (returnValue.Value != DBNull.Value) ? Convert.ToInt32(returnValue.Value) : -1;
                return result;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }


        //insert new author SP
        private SqlCommand CreateCommandWithStoredProcedureInsertNewAuthor(String spName, SqlConnection con, Author a)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text


            cmd.Parameters.AddWithValue("@AuthorName", a.Name);
            cmd.Parameters.AddWithValue("@Gender", a.Gender);
            cmd.Parameters.AddWithValue("@Nationality", a.Nationality);
            cmd.Parameters.AddWithValue("@DateOfBirth", a.DateOfBirth);

            return cmd;
        }

        //rebuild the authorAndBooks table
        public int RebuildAuthorsAndBooks()
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            try
            {
                cmd = new SqlCommand("SP_RebuildAuthorsAndBooks", con); // create the command
                cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command

                int rowsAffected = cmd.ExecuteNonQuery(); // execute the stored procedure

                return rowsAffected; // return the number of rows affected
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        // Get the haveRead status for a specific book and user
        public bool GetHaveReadStatus(int userId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // Create the connection
            }
            catch (Exception ex)
            {
                // Write to log
                throw (ex);
            }

            // Helper method to build the insert string
            cmd = CreateCommandWithStoredProcedureGetHaveReadStatus("SP_GetHaveReadStatus", con, userId, bookId); // Create the command

            try
            {
                object result = cmd.ExecuteScalar(); // Execute the command and get the scalar result
                return Convert.ToBoolean(result); // Convert the result to boolean and return
            }
            catch (Exception ex)
            {
                // Write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // Close the DB connection
                    con.Close();
                }
            }
        }

        // Get the haveRead status for a specific book and user SP
        private SqlCommand CreateCommandWithStoredProcedureGetHaveReadStatus(string spName, SqlConnection con, int userId, int bookId)
        {
            SqlCommand cmd = new SqlCommand(); // Create the command object

            cmd.Connection = con; // Assign the connection to the command object

            cmd.CommandText = spName; // Can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10; // Time to wait for the execution, the default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // The type of the command, can also be text

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            return cmd;
        }

        //update have read status
        public int UpdateHaveReadStatus(int userId, int bookId, bool currentStatus)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureUpdateHaveReadStatus("SP_UpdateHaveReadStatus", con, userId, bookId, currentStatus); // create the command

            try
            {
                int numEffected = cmd.ExecuteNonQuery(); // execute the command
                return numEffected;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //update have read status SP
        private SqlCommand CreateCommandWithStoredProcedureUpdateHaveReadStatus(string spName, SqlConnection con, int userId, int bookId, bool currentStatus)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object

            cmd.CommandText = spName; // set the stored procedure name

            cmd.CommandTimeout = 10; // set command timeout

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the type of command

            // Add parameters
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@bookId", bookId);
            cmd.Parameters.AddWithValue("@currentStatus", currentStatus);

            return cmd;
        }

        //get books by author ID
        public List<Book> GetBooksByAuthorIDFromDB(int authorID)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // Create the command with the stored procedure
            cmd = CreateCommandWithStoredProcedureGetBooksByAuthorID("SP_GetBooksByAuthorID", con, authorID);

            List<Book> books = new List<Book>();

            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                while (dataReader.Read())
                {
                    Book b = new Book();
                    b.Id = Convert.ToInt32(dataReader["Id"]);
                    b.Title = dataReader["Title"].ToString();
                    b.Authors = dataReader["Authors"].ToString();
                    b.Publisher = dataReader["Publisher"].ToString();
                    b.PublishDate = dataReader["PublishedDate"].ToString();
                    b.Description = dataReader["Description"].ToString();
                    b.ImageReference = dataReader["Thumbnail"].ToString();
                    b.Categories = dataReader["Categories"].ToString();
                    b.Language = dataReader["Language"].ToString();
                    b.PageCount = Convert.ToInt32(dataReader["PageCount"]);
                    b.Price = Convert.ToInt32(dataReader["Price"]);
                    b.IsEbook = Convert.ToBoolean(dataReader["IsEbook"]);
                    b.IsActive = Convert.ToBoolean(dataReader["isActive"]);

                    books.Add(b);
                }
                return books;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        //get books by author ID
        private SqlCommand CreateCommandWithStoredProcedureGetBooksByAuthorID(string spName, SqlConnection con, int authorID)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object
            cmd.Connection = con;              // assign the connection to the command object
            cmd.CommandText = spName;          // stored procedure name
            cmd.CommandTimeout = 10;           // Time to wait for the execution, default is 30 seconds
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            cmd.Parameters.AddWithValue("@AuthorID", authorID);

            return cmd;
        }

        // Delete a book from the user's wishlist
        public int deleteBookFromWishList(int userId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the delete command with stored procedure
            cmd = CreateCommandWithStoredProcedureDeleteBook("SP_DeleteBookFromWishList", con, userId, bookId);

            try
            {
                SqlParameter returnValue = new SqlParameter();
                returnValue.Direction = System.Data.ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                cmd.ExecuteNonQuery(); // execute the command

                // Safely get the return value from the stored procedure
                int result = (returnValue.Value != DBNull.Value) ? Convert.ToInt32(returnValue.Value) : -1;
                return result;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        // Delete a book from the user's wishlist SP
        private SqlCommand CreateCommandWithStoredProcedureDeleteBook(String spName, SqlConnection con, int userId, int bookId)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;          // specify the stored procedure name

            cmd.CommandTimeout = 10;           // time to wait for the execution (default is 30 seconds)

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command

            // Add parameters to the command
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            return cmd;
        }

        // Get all users books for a specific user
        public List<Book> GetAllUsersBooks(int userId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // Create the command and pass the userId parameter
            cmd = CreateCommandWithStoredProcedureGetAllUsersBooks("SP_GetAllUsersReadBooks", con, userId); // create the command

            List<Book> Books = new List<Book>();

            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dataReader.Read())
                {
                    Book b = new Book();
                    b.Id = Convert.ToInt32(dataReader["ID"]);
                    b.Title = dataReader["Title"].ToString();
                    b.Authors = dataReader["Authors"].ToString();
                    b.Publisher = dataReader["Publisher"].ToString();
                    b.PublishDate = dataReader["PublishedDate"].ToString();
                    b.Description = dataReader["Description"].ToString();
                    b.ImageReference = dataReader["Thumbnail"].ToString();
                    b.Categories = dataReader["Categories"].ToString();
                    b.Language = dataReader["Language"].ToString();
                    b.PageCount = Convert.ToInt32(dataReader["PageCount"]);
                    b.Price = Convert.ToInt32(dataReader["Price"]);
                    b.IsEbook = Convert.ToBoolean(dataReader["IsEbook"]);
                    b.IsActive = Convert.ToBoolean(dataReader["isActive"]);

                    Books.Add(b);
                }
                return Books;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }
        }

        // Get all users books for a specific user SP
        private SqlCommand CreateCommandWithStoredProcedureGetAllUsersBooks(string spName, SqlConnection con, int userId)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // can be Select, Insert, Update, Delete 
            cmd.CommandTimeout = 10; // Time to wait for the execution' The default is 30 seconds
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            // Add the userId parameter to the command
            cmd.Parameters.AddWithValue("@UserId", userId);

            return cmd;
        }

        //get dictionary of all users and books from private librarry (instead of adHoc object)
        public List<Dictionary<string, object>> GetAllUsersBooksFromLibrary()
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGetAllUsersBooksFromLibrary("SP_GetReadBooksWithCount", con); // create the command

            List<Dictionary<string, object>> Books = new List<Dictionary<string, object>>();

            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dataReader.Read())
                {
                    var bookData = new Dictionary<string, object>();
                    bookData["Id"] = Convert.ToInt32(dataReader["ID"]);
                    bookData["Title"] = dataReader["Title"].ToString();
                    bookData["Authors"] = dataReader["Authors"].ToString();
                    bookData["Publisher"] = dataReader["Publisher"].ToString();
                    bookData["PublishDate"] = dataReader["PublishedDate"].ToString();
                    bookData["Description"] = dataReader["Description"].ToString();
                    bookData["ImageReference"] = dataReader["Thumbnail"].ToString();
                    bookData["Categories"] = dataReader["Categories"].ToString();
                    bookData["Language"] = dataReader["Language"].ToString();
                    bookData["PageCount"] = Convert.ToInt32(dataReader["PageCount"]);
                    bookData["Price"] = Convert.ToInt32(dataReader["Price"]);
                    bookData["IsEbook"] = Convert.ToBoolean(dataReader["IsEbook"]);
                    bookData["IsActive"] = Convert.ToBoolean(dataReader["isActive"]);
                    bookData["ReadCount"] = Convert.ToInt32(dataReader["ReadCount"]); // Add ReadCount to dictionary

                    Books.Add(bookData);
                }
                return Books;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }


        //get dictionary of all users and books from private librarry SP
        private SqlCommand CreateCommandWithStoredProcedureGetAllUsersBooksFromLibrary(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // can be Select, Insert, Update, Delete 
            cmd.CommandTimeout = 10; // Time to wait for the execution' The default is 30 seconds
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            // Add the userId parameter to the command


            return cmd;
        }

        //update book availabillity
        public int UpdateIsBookAvailable(int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureUpdateIsBookAvailable("SP_UpdateIsBookAvailable", con, bookId); // create the command

            try
            {
                SqlParameter returnValue = new SqlParameter();
                returnValue.Direction = System.Data.ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                cmd.ExecuteNonQuery(); // execute the command

                int result = (returnValue.Value != DBNull.Value) ? Convert.ToInt32(returnValue.Value) : -1;
                return result;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //update book availabillity sp
        private SqlCommand CreateCommandWithStoredProcedureUpdateIsBookAvailable(String spName, SqlConnection con, int bookId)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object

            cmd.CommandText = spName; // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10; // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            cmd.Parameters.AddWithValue("@BookId", bookId);

            return cmd;
        }

        //Get all users
        public List<Users> GetAllUsers()
        {

            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            // helper method to build the insert string

            cmd = CreateCommandWithStoredProcedureGetAllUsers("SP_GetAllUsers", con);             // create the command

            List<Users> users = new List<Users>();



            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                //int numEffected = cmd.ExecuteNonQuery(); // execute the command
                //return numEffected;
                while (dataReader.Read())
                {
                    Users u = new Users();
                    u.Id = Convert.ToInt32(dataReader["UserId"]);
                    u.Name = dataReader["UserName"].ToString();
                    u.Email = dataReader["email"].ToString();
                    u.Password = dataReader["password"].ToString();
                    u.IsAdmin = Convert.ToBoolean(dataReader["IsAdmin"]);
                    u.IsActive = Convert.ToBoolean(dataReader["isActive"]);

                    users.Add(u);
                }
                return users;
            }
            catch (Exception ex)
            {
                // write to log
                throw (ex);
            }

            finally
            {
                if (con != null)
                {
                    // close the db connection
                    con.Close();
                }
            }

        }

        //get all users sp
        private SqlCommand CreateCommandWithStoredProcedureGetAllUsers(String spName, SqlConnection con)
        {

            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con;              // assign the connection to the command object

            cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

            cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text



            return cmd;
        }

        //create purchase requests
        public int CreatePurchaseRequest(int buyerId, int ownerId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {

                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureCreatePurchaseRequest("SP_CreatePurchaseRequest", con);

            cmd.Parameters.AddWithValue("@BuyerId", buyerId);
            cmd.Parameters.AddWithValue("@OwnerId", ownerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                decimal requestIdDecimal = (decimal)cmd.ExecuteScalar(); // Execute command and return value
                int requestId = (int)requestIdDecimal; // Convert from decimal to int
                return requestId;
            }
            catch (Exception ex)
            {

                throw (ex);
            }
            finally
            {
                if (con != null)
                {

                    con.Close();
                }
            }
        }

        //create purchase requests SP 
        private SqlCommand CreateCommandWithStoredProcedureCreatePurchaseRequest(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // Create command object

            cmd.Connection = con; // Assign connection to command
            cmd.CommandText = spName; // Set stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // Set command type as stored procedure

            return cmd;
        }

        //get owner id by book id
        public short GetOwnerIdByBookId(int bookId)  // Notice we return `short` to match `smallint` in SQL
        {
            SqlConnection con;
            SqlCommand cmd;
            SqlDataReader dr;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }

            cmd = CreateCommandWithStoredProcedureGetOwnerIdByBookId("SP_GetUserIdByBookID", con);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                dr = cmd.ExecuteReader();
                short ownerId = 0;  // Use `short` to match `smallint`
                if (dr.Read())
                {
                    ownerId = (short)dr["userId"];  // Cast to `short` instead of `int`
                }
                return ownerId;
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //get owner id by book id SP
        private SqlCommand CreateCommandWithStoredProcedureGetOwnerIdByBookId(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //get purchase request Status
        public string GetPurchaseRequestStatus2(int bookId, int buyerId)
        {
            string status = "";
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return status; // return empty string on error
            }

            cmd = CreateCommandWithStoredProcedureGetRequestStatus("SP_GetPurchaseRequestStatus", con);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    status = reader["statusRequest"].ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }

            return status;
        }

        //get purchase request Status SP
        private SqlCommand CreateCommandWithStoredProcedureGetRequestStatus(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object
            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        ///get buyer id by book id and owner id
        public int[] GetBuyerIds(int ownerId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // Create database connection
            }
            catch (Exception ex)
            {
                // Write error to log
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGetBuyerIds("SP_GetBuyerIdsByBookAndOwner", con);

            cmd.Parameters.AddWithValue("@OwnerId", ownerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            List<int> buyerIds = new List<int>();

            try
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        buyerIds.Add(reader.GetInt16(0)); // Add buyerId to list as short, which can be converted to int
                    }
                }

                return buyerIds.ToArray(); // Convert list to array and return it
            }
            catch (Exception ex)
            {
                // Write error to log
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    // Close database connection
                    con.Close();
                }
            }
        }

        ///get buyer id by book id and owner id SP
        private SqlCommand CreateCommandWithStoredProcedureGetBuyerIds(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand();

            cmd.Connection = con;
            cmd.CommandText = spName;
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            return cmd;
        }

        //Get All purchase request by ownerId
        public List<PurchaseFromUser> GetPurchaseRequestsByOwnerId(int ownerId)
        {
            SqlConnection con;
            SqlCommand cmd;
            SqlDataReader dr;
            List<PurchaseFromUser> purchaseRequests = new List<PurchaseFromUser>();

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }

            cmd = CreateCommandWithStoredProcedureGetPurchaseRequestsByOwnerId("SP_GetPurchaseRequestsByOwnerId", con);
            cmd.Parameters.AddWithValue("@OwnerId", ownerId);

            try
            {
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    PurchaseFromUser request = new PurchaseFromUser
                    {
                        Id = (int)dr["Id"],
                        BuyerId = (short)dr["buyerId"],
                        OwnerId = (short)dr["ownerId"],
                        BookId = (int)dr["bookId"],
                        StatusRequest = dr["statusRequest"].ToString()
                    };
                    purchaseRequests.Add(request);
                }
                return purchaseRequests;
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //Get All purchase request by ownerId SP
        private SqlCommand CreateCommandWithStoredProcedureGetPurchaseRequestsByOwnerId(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //update purchase request status
        public int UpdatePurchaseRequestStatus(int buyerId, int ownerId, int bookId, string statusRequest)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw ex;
            }

            cmd = CreateCommandWithStoredProcedureUpdateStatus("SP_UpdatePurchaseRequestStatus", con);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);
            cmd.Parameters.AddWithValue("@OwnerId", ownerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.Parameters.AddWithValue("@StatusRequest", statusRequest);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the command
                return rowsAffected;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //update purchase request status SP
        private SqlCommand CreateCommandWithStoredProcedureUpdateStatus(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = spName;
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            return cmd;
        }

        //change the status of pending requests to canceled
        public int UpdatePendingRequestsToCanceled(int ownerId, int bookId, int buyerId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }

            cmd = CreateCommandWithStoredProcedureUpdatePendingRequestsToCanceled("SP_UpdatePendingRequestsToCanceled", con);
            cmd.Parameters.AddWithValue("@OwnerId", ownerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the command
                return rowsAffected;
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //change the status of pending requests to canceled SP
        private SqlCommand CreateCommandWithStoredProcedureUpdatePendingRequestsToCanceled(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //get approved books
        public List<int> GetApprovedBooksByBuyerId(int buyerId)
        {
            SqlConnection con;
            SqlCommand cmd;
            SqlDataReader dr;
            List<int> bookIds = new List<int>();

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }

            cmd = CreateCommandWithStoredProcedure("SP_GetApprovedBooksByBuyerId", con);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);

            try
            {
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int bookId = Convert.ToInt32(dr["bookId"]);
                    bookIds.Add(bookId);
                }
                return bookIds;
            }
            catch (Exception ex)
            {
                throw ex; // log the error
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //get approved books sp
        private SqlCommand CreateCommandWithStoredProcedure(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }
        //delete canceled requests
        public bool DeleteCanceledRequests(int ownerId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false; // indicate failure
            }

            cmd = CreateCommandWithStoredProcedureDeleteCanceledRequests("SP_DeleteCanceledRequests", con);
            cmd.Parameters.AddWithValue("@OwnerId", ownerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the stored procedure
                if (rowsAffected > 0)
                {
                    return true; // success
                }
                else
                {
                    Console.WriteLine("No rows affected.");
                    return false; // failure
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false; // indicate failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //delete canceled requests SP
        private SqlCommand CreateCommandWithStoredProcedureDeleteCanceledRequests(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //delete approved request
        public bool DeleteApprovedRequests(int buyerId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false; // indicate failure
            }

            cmd = CreateCommandWithStoredProcedureDeleteApprovedRequests("SP_RemoveTheApprovedRequest", con);
            cmd.Parameters.AddWithValue("@buyerId", buyerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the stored procedure
                if (rowsAffected > 0)
                {
                    return true; // success
                }
                else
                {
                    Console.WriteLine("No rows affected.");
                    return false; // failure
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false; // indicate failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //delete approved request SP
        private SqlCommand CreateCommandWithStoredProcedureDeleteApprovedRequests(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //add rating to book
        public bool AddOrUpdateBookRating(int bookId, int userId, int rating)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false; // indicate failure
            }

            cmd = CreateCommandWithStoredProcedureAddOrUpdateBookRating("SP_AddOrUpdateBookRating", con);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Rating", rating);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the stored procedure
                if (rowsAffected > 0)
                {
                    return true; // success
                }
                else
                {
                    Console.WriteLine("No rows affected.");
                    return false; // failure
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false; // indicate failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //add rating to book SP
        private SqlCommand CreateCommandWithStoredProcedureAddOrUpdateBookRating(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //get books rating
        public double GetBookRating(int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return 0; // indicate failure by returning 0
            }

            cmd = CreateCommandWithStoredProcedureGetBookRating("SP_GetBookRating", con);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                object result = cmd.ExecuteScalar(); // execute the stored procedure and get the result
                if (result != DBNull.Value)
                {
                    return Convert.ToDouble(result); // success, return the average rating
                }
                else
                {
                    Console.WriteLine("No ratings found.");
                    return 0; // if no ratings are found, return 0
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return 0; // indicate failure by returning 0
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        ////get books rating SP
        private SqlCommand CreateCommandWithStoredProcedureGetBookRating(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //get top rated books
        public List<Dictionary<string, object>> GetTopRatedBooks()
        {
            SqlConnection con;
            SqlCommand cmd;
            List<Dictionary<string, object>> topRatedBooks = new List<Dictionary<string, object>>();

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            cmd = CreateCommandWithStoredProcedureGetTopRatedBooks("SP_GetTopRatedBooks", con); // create the command

            try
            {
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dataReader.Read())
                {
                    var bookData = new Dictionary<string, object>();
                    bookData["BookId"] = Convert.ToInt32(dataReader["BookId"]);
                    bookData["AverageRating"] = Convert.ToDouble(dataReader["AverageRating"]);

                    topRatedBooks.Add(bookData);
                }
                return topRatedBooks;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        // Get top rated books sp
        private SqlCommand CreateCommandWithStoredProcedureGetTopRatedBooks(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandTimeout = 10; // Time to wait for the execution; default is 30 seconds
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

            // No additional parameters required in this case

            return cmd;
        }

        //delete pending or canceled request
        public bool DeletePendingOrCanceledRequest(int buyerId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false; // indicate failure
            }

            cmd = CreateCommandWithStoredProcedureDeletePendingOrCanceledRequest("SP_DeletePendingOrCanceledRequest", con);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the stored procedure
                if (rowsAffected > 0)
                {
                    return true; // success
                }
                else
                {
                    Console.WriteLine("No rows affected.");
                    return false; // failure
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false; // indicate failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //delete pending or canceled request SP
        private SqlCommand CreateCommandWithStoredProcedureDeletePendingOrCanceledRequest(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object

            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure

            return cmd;
        }

        //delete buyer request
        public bool RemoveBuyerPurchaseRequest(int buyerId, int ownerId, int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // create the connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false; // indicate failure
            }

            cmd = CreateDeleteBuyerRequestCommand("SP_DeleteBuyerRequest", con);
            cmd.Parameters.AddWithValue("@BuyerId", buyerId);
            cmd.Parameters.AddWithValue("@OwnerId", ownerId);
            cmd.Parameters.AddWithValue("@BookId", bookId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // execute the stored procedure
                return rowsAffected > 0; // success if rows were affected
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false; // indicate failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // close the db connection
                }
            }
        }

        //delete buyer request sp
        private SqlCommand CreateDeleteBuyerRequestCommand(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // create the command object
            cmd.Connection = con; // assign the connection to the command object
            cmd.CommandText = spName; // set the stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // set the command type as stored procedure
            return cmd;
        }

        //create quiz
        public bool CreateQuizQuestion(int userId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false;
            }

            cmd = CreateQuizQuestionCommand("SP_CallAllQuestionsProcedure", con, userId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false;
            }
            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
        }

        //create quiz sp
        private SqlCommand CreateQuizQuestionCommand(string spName, SqlConnection con, int userId)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = spName;
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // Add the UserID parameter to the command
            cmd.Parameters.AddWithValue("@UserID", userId);

            return cmd;
        }

        //get quiz questions
        public List<QuizQuestion> GetQuizQuestions(int userId,int numberOfQuestions)
        {
            SqlConnection con;
            SqlCommand cmd;
            SqlDataReader dr;

            try
            {
                con = connect("myProjDB"); // Create database connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return null; // In case of connection failure
            }

            cmd = CreateGetQuestionsCommand("SP_GetQuizQuestions2", con ,userId, numberOfQuestions);

            try
            {
                dr = cmd.ExecuteReader(); // Execute command and get results

                List<QuizQuestion> questions = new List<QuizQuestion>();

                while (dr.Read())
                {
                    QuizQuestion question = new QuizQuestion
                    {
                        QuestionId = (int)dr["QuestionId"],
                        UserId = (int)dr["UserId"],
                        QuestionText = (string)dr["QuestionText"],
                        CorrectAnswer = (string)dr["CorrectAnswer"],
                        WrongAnswer1 = (string)dr["WrongAnswer1"],
                        WrongAnswer2 = (string)dr["WrongAnswer2"],
                        WrongAnswer3 = (string)dr["WrongAnswer3"]
                    };
                    questions.Add(question);
                }

                return questions;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return null;
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // Close connection
                }
            }
        }

        //get quiz questions sp
        private SqlCommand CreateGetQuestionsCommand(string spName, SqlConnection con, int userId, int numberOfQuestions)
        {
            SqlCommand cmd = new SqlCommand(); // Create command object
            cmd.Connection = con; // Assign connection to command object
            cmd.CommandText = spName; // Set procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // Set command type as stored procedure

            cmd.Parameters.AddWithValue("@UserId", userId); // Add parameter
            cmd.Parameters.AddWithValue("@NumberOfQuestions", numberOfQuestions); // Add parameter

            return cmd;
        }

        //delete questions from the DB
        public bool DeleteQuestionsByUserId(int userId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // Create database connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return false; // Return false in case of database connection failure
            }

            cmd = CreateDeleteQuestionsCommand("SP_DeleteQuizQuestionsByUser", con, userId);

            try
            {
                int rowsAffected = cmd.ExecuteNonQuery(); // Execute stored procedure

                return rowsAffected > 0; // Return true if rows deleted, otherwise false
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return false; // Return false in case of procedure execution failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // Close database connection
                }
            }
        }

        //delete questions from the DB SP
        private SqlCommand CreateDeleteQuestionsCommand(string spName, SqlConnection con, int userId)
        {
            SqlCommand cmd = new SqlCommand(); // Create new SqlCommand object
            cmd.Connection = con; // Assign connection to command
            cmd.CommandText = spName; // Set stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // Set command type as stored procedure

            cmd.Parameters.AddWithValue("@UserId", userId); // Add UserId parameter to procedure

            return cmd;
        }

        //get book description
        public string GetBookDescriptionById(int bookId)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // Create database connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return null; // Return null in case of database connection failure
            }

            cmd = CreateGetBookDescriptionCommand("SP_GetBookDescription", con, bookId);

            try
            {
                object result = cmd.ExecuteScalar(); // Execute stored procedure and return first result

                return result != null ? result.ToString() : null; // Return description if found, otherwise null
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return null; // Return null in case of procedure execution failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // Close database connection
                }
            }
        }

        //get book description SP
        private SqlCommand CreateGetBookDescriptionCommand(string spName, SqlConnection con, int bookId)
        {
            SqlCommand cmd = new SqlCommand(); // Create new SqlCommand object
            cmd.Connection = con; // Assign connection to command
            cmd.CommandText = spName; // Set stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // Set command type as stored procedure

            cmd.Parameters.AddWithValue("@BookId", bookId); // Add BookId parameter to procedure

            return cmd;
        }


        //get author appearance count
        public Dictionary<string, int> GetAuthorAppearanceCount()
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                con = connect("myProjDB"); // Create database connection
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");
                return null; // Return null in case of database connection failure
            }

            cmd = CreateGetAuthorAppearanceCountCommand("SP_GetAuthorAppearanceCount", con);

            try
            {
                SqlDataReader reader = cmd.ExecuteReader(); // Execute stored procedure and return results

                Dictionary<string, int> authorAppearanceDict = new Dictionary<string, int>();

                while (reader.Read())
                {
                    string authorName = reader["AuthorName"].ToString();
                    int appearanceCount = Convert.ToInt32(reader["AppearanceCount"]);
                    authorAppearanceDict.Add(authorName, appearanceCount); // Add author name and appearance count to dictionary
                }

                return authorAppearanceDict; // Return dictionary
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                return null; // Return null in case of procedure execution failure
            }
            finally
            {
                if (con != null)
                {
                    con.Close(); // Close database connection
                }
            }
        }

        //create command for GetAuthorAppearanceCount SP
        private SqlCommand CreateGetAuthorAppearanceCountCommand(string spName, SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(); // Create new SqlCommand object
            cmd.Connection = con; // Assign connection to command
            cmd.CommandText = spName; // Set stored procedure name
            cmd.CommandType = System.Data.CommandType.StoredProcedure; // Set command type as stored procedure

            return cmd;
        }



    }
}
