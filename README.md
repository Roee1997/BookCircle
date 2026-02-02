# BookCircle - Community Book Sharing Platform

[![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![JavaScript](https://img.shields.io/badge/JavaScript-ES6+-F7DF1E?logo=javascript&logoColor=black)](https://developer.mozilla.org/en-US/docs/Web/JavaScript)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3.3-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

A modern, full-stack book-sharing platform that connects readers through a collaborative library ecosystem. Exchange physical books, access digital collections, rate your reads, and build a community of book lovers - all with an Apple-inspired, elegant user interface.

**Quick Links:** [Platform Overview](#platform-overview) • [Features](#features) • [Tech Stack](#technology-stack) • [Quick Start](#quick-start) • [API Docs](#api-overview)

---

## Table of Contents

- [Platform Overview](#platform-overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Design Philosophy](#design-philosophy)
- [Architecture](#architecture)
- [Quick Start](#quick-start)
- [Project Structure](#project-structure)
- [API Overview](#api-overview)
- [Database Schema](#database-schema)
- [Contributing](#contributing)
- [License](#license)

---

## Platform Overview

**BookCircle** is a collaborative book-sharing ecosystem designed to solve a common problem: books sitting unused on shelves while other readers eagerly search for them. Our platform creates a dynamic circulation system where community members can discover, collect, and exchange both digital and physical books within a trusted network.

### How It Works

#### 📚 Digital Books - Unlimited Access
Digital books are available to all users simultaneously. Add them to your library, read them, rate them, and build your digital collection without limits. Perfect for popular titles that multiple readers want to enjoy at the same time.

#### 📖 Physical Books - Smart Circulation
Physical books use intelligent availability tracking. When a user adds a physical book to their library, it becomes temporarily unavailable to other members, preventing the frustration of double-booking. Once they've finished reading and return it to circulation, the book flows to the next reader. This ensures books keep moving through the community instead of gathering dust.

#### 🤝 Book Trading System
Browse books owned by other community members and send purchase or trade requests. Book owners receive notifications and can approve or decline requests, creating a transparent peer-to-peer exchange system built on trust. No more buying books you'll only read once - share them with fellow readers instead.

#### 🌟 The Result
Instead of books sitting forgotten on shelves, they flow continuously through an engaged community. More readers discover hidden gems, more discussions happen, and together we build a sustainable reading culture where access matters more than ownership.

---

### Platform Screenshots

#### Homepage - Discover Your Next Read
![Homepage](Project%20screenshots/1.homePage.png)
*Main landing page featuring the complete book catalog with search functionality, top-rated books showcase, and intuitive navigation with centered buttons. The clean, Apple-inspired design makes browsing a pleasure.*

#### Admin Dashboard - Platform Analytics
![Admin Dashboard Statistics](Project%20screenshots/9.admin.png)
*Comprehensive admin dashboard displaying three key analytics tables: Books in Private Libraries (showing circulation patterns), Users List (with clickable rows to view individual libraries), and Author Appearances in Private Libraries (tracking author popularity). Modern DataTables design with responsive layouts.*

#### Admin Dashboard - Book Management
![Admin Books Management](Project%20screenshots/10.admin-show%20books%20data.png)
*Advanced book management interface with inline editing capabilities. Admins can update book details, toggle availability, mark books as digital/physical, and manage the entire catalog directly from the DataTable. Features sorting, searching, and pagination for efficient book administration.*

#### Admin Dashboard - Add New Books
![Admin Add New Book](Project%20screenshots/11.admin-insert%20new%20book.png)
*Streamlined form for adding new books to the platform catalog. Includes fields for title, author, description, price, publication details, and book type (digital/physical). Clean validation and user-friendly interface makes book entry efficient.*

#### Book Details - Deep Dive
![Book Details Page](Project%20screenshots/2.bookDetails.png)
*Detailed book view showcasing comprehensive information: title, author, description, ratings, price, and availability status. Users can rate books with the 5-star system, add books to their wishlist, and see real-time availability for physical copies.*

#### My Library - Wishlist Management
![My Library Wishlist](Project%20screenshots/3.myLibrary-my%20wish%20list.png)
*Personal wishlist featuring all books you want to read. Track reading status with the "Have Read" toggle, view book details, and manage your reading queue. The active navigation indicator shows which library section you're viewing.*

#### My Library - Reading History
![My Library Reading History](Project%20screenshots/4.myLibrary-books%20i%20have%20read.png)
*Track your reading journey with the completed books section. Revisit books you've finished, see your ratings, and maintain a record of your literary accomplishments. Perfect for remembering which books in a series you've completed.*

#### My Library - Book Trading
![My Library Book Trading](Project%20screenshots/5.myLibrary-Books%20purchased-Books%20available%20for%20purchase.png)
*Book trading interface showing three key sections: Books Available for Purchase (browse books from other users), Books I Purchased (track approved acquisitions), and User Purchase Requests (manage incoming requests for your books). The parent-child navigation keeps the "Books Purchased" button highlighted while viewing subsections.*

#### Authors Directory
![Authors Page](Project%20screenshots/6.authors.png)
*Browse comprehensive author profiles featuring names, nationalities, genders, and birth dates. Each author card includes a "Click To Show Books" button to explore their complete bibliography. Responsive grid layout adapts to any screen size.*

#### Author's Book Collection
![Author's Books Display](Project%20screenshots/7.authors-click%20to%20show%20books.png)
*View all books by a specific author in an elegant grid layout. Shows book covers, titles, authors (for collaborations), and prices. Includes a "Go back to Authors" button for easy navigation. If an author has no books, a user-friendly message explains the situation.*

#### Knowledge Testing
![Quiz Generation](Project%20screenshots/8.quizes.png)
*Auto-generated multiple-choice quizzes based on books in your personal library. Test your comprehension and retention of what you've read. Questions are dynamically created from your reading history, making each quiz unique and personalized.*

---

## Features

### 🌐 Core Platform Features
- **Book Sharing Ecosystem** - Community-driven platform connecting readers through shared resources
- **Smart Availability System** - Physical books are unavailable when borrowed, preventing double-booking
- **Hybrid Book Support** - Digital books (unlimited access) + Physical books (one-at-a-time circulation)
- **Peer-to-Peer Trading** - Direct book exchange with transparent request/approval workflow

### 👤 User Features
- **Secure Authentication** - Role-based access control (Admin/User) with personalized dashboards
- **Advanced Book Catalog** - Browse, search, and filter thousands of books by title, author, category, and description
- **5-Star Rating System** - Rate books and discover top-rated titles recommended by the community
- **Personal Library Management** - Organize wishlist, track reading history (read/unread status), and manage your collection
- **Book Request System** - Request physical books from other users with built-in approval workflow
- **Auto-Generated Quizzes** - Test comprehension with multiple-choice quizzes created from your reading history
- **Author Discovery** - Browse detailed author profiles and explore their complete bibliographies

### 🛠️ Admin Features
- **Modern Admin Dashboard** - Apple-inspired design with responsive DataTables and smooth animations
- **Complete CRUD Operations** - Create, read, update, and delete books with inline editing
- **Platform Analytics** - View real-time statistics on book circulation, user engagement, and author popularity
- **User Management** - Browse all registered users and explore their personal libraries
- **Inline Editing** - Quick book updates directly in the data table without page reloads
- **Book Availability Control** - Manage digital/physical book flags and circulation status

---

## Technology Stack

| Layer | Technologies |
|-------|-------------|
| **Backend** | ASP.NET Core 6.0 Web API, C# |
| **Database** | SQL Server with 40+ Stored Procedures |
| **Frontend** | Vanilla JavaScript (ES6+), jQuery 3.6.1 |
| **UI Framework** | Bootstrap 5.3.3, Font Awesome 5.15.4 |
| **Additional** | SweetAlert2, DataTables, Swagger/OpenAPI |
| **Architecture** | Three-tier backend (Controllers → BL → DAL), Multi-page frontend |

### Key Dependencies

**Backend Packages:**
- `Swashbuckle.AspNetCore` 6.5.0 - API documentation
- `System.Data.SqlClient` 4.8.6 - Database connectivity

**Frontend Libraries:**
- jQuery 3.6.1 - DOM manipulation and AJAX
- Bootstrap 5.3.3 - Responsive UI components
- SweetAlert2 v11 - Beautiful alerts and modals
- DataTables - Interactive data tables for admin panel
- Font Awesome 5.15.4 - Icons for ratings and UI

---

## Design Philosophy

### Modern, Apple-Inspired UI

The platform features a carefully crafted design system inspired by Apple's Human Interface Guidelines, emphasizing clarity, depth, and purpose. Every interaction has been refined to feel responsive, intuitive, and delightful.

**Design Principles:**
- **Clean & Minimal** - Distraction-free reading experience with purposeful whitespace and clear visual hierarchy
- **Responsive Design** - Seamless experience across desktop, tablet, and mobile devices with adaptive layouts
- **Design System** - Consistent design tokens (colors, spacing, typography, shadows, borders) applied across all 13 pages
- **Smooth Interactions** - Subtle animations, hover effects, and transitions provide immediate visual feedback
- **Accessibility** - High contrast ratios (4.5:1+), keyboard navigation support, and ARIA labels for screen readers

**Visual Highlights:**
- Gradient backgrounds with subtle color transitions for depth
- Card-based layouts with soft shadows and hover elevation effects
- Interactive DataTables with inline editing and modern pagination
- 5-star rating system with golden star icons and real-time feedback
- Centered navigation with active state indicators (green highlight + bottom bar)
- Button states with transform animations (hover lift, active press)
- Responsive book cards that scale and lift on hover

**Technical Implementation:**
- CSS custom properties (CSS variables) for design tokens
- Hardware-accelerated transforms for smooth 60fps animations
- Mobile-first responsive breakpoints
- Modern flexbox and grid layouts

The result is a platform that doesn't just function well - it feels good to use.

---

## Architecture

```
┌─────────────────────────────────────┐
│   Frontend (jQuery + Bootstrap)     │
│   - 13 HTML Pages                   │
│   - LocalStorage Session Mgmt       │
└─────────────┬───────────────────────┘
              │ AJAX Calls
              ▼
┌─────────────────────────────────────┐
│   Backend (ASP.NET Core 6.0 API)    │
│   ┌──────────────────────────────┐  │
│   │  Controllers (6 APIs)        │  │
│   │  ├─ Users                    │  │
│   │  ├─ Books                    │  │
│   │  ├─ Authors                  │  │
│   │  ├─ booksRating              │  │
│   │  ├─ Quizs                    │  │
│   │  └─ PurchaseFromUser         │  │
│   └────────┬─────────────────────┘  │
│            ▼                        │
│   ┌──────────────────────────────┐  │
│   │  Business Logic Layer (BL)   │  │
│   │  - Domain Models & Rules     │  │
│   └────────┬─────────────────────┘  │
│            ▼                        │
│   ┌──────────────────────────────┐  │
│   │  Data Access Layer (DAL)     │  │
│   │  - DBservices.cs             │  │
│   └────────┬─────────────────────┘  │
└────────────┼────────────────────────┘
             ▼
┌─────────────────────────────────────┐
│   SQL Server Database               │
│   - 7 Core Tables                   │
│   - 40+ Stored Procedures           │
└─────────────────────────────────────┘
```

**Design Patterns:**
- Three-tier architecture with clear separation of concerns
- Repository pattern (DBservices)
- RESTful API design
- CORS-enabled for frontend-backend communication

---

## Quick Start

### Prerequisites

- .NET SDK 6.0+ ([Download](https://dotnet.microsoft.com/download/dotnet/6.0))
- SQL Server 2016+ ([Download](https://www.microsoft.com/sql-server/sql-server-downloads))
- Modern web browser (Chrome, Firefox, Edge)
- Visual Studio 2022 or VS Code (recommended)

### Backend Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd BookCircle/Backend
   ```

2. **Configure database connection**

   Edit `appsettings.json` and update the connection string:
   ```json
   {
     "ConnectionStrings": {
       "myProjDB": "Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;User ID=YOUR_USER;Password=YOUR_PASSWORD"
     }
   }
   ```

   Or use Windows Authentication:
   ```json
   {
     "ConnectionStrings": {
       "myProjDB": "Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;Integrated Security=True"
     }
   }
   ```

3. **Restore packages and run**
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```

4. **Access the API**
   - API: `https://localhost:7028` (or the port shown in console)
   - Swagger UI: `https://localhost:7028/swagger`

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd ../Frontend
   ```

2. **Update API URL (if needed)**

   Edit `Scripts/ajaxCalls.js` if your backend runs on a different port

3. **Serve the frontend**

   **Option 1 - Live Server (VS Code):**
   - Install Live Server extension
   - Right-click `HtmlPages/HomePage.html` → "Open with Live Server"

   **Option 2 - Simple HTTP Server:**
   ```bash
   # Using Python
   python -m http.server 8000

   # Using Node.js
   npx http-server -p 8000
   ```

4. **Access the application**
   - Frontend: `http://127.0.0.1:5500/HtmlPages/HomePage.html` (if using Live Server)
   - Or: `http://localhost:8000/HtmlPages/HomePage.html` (if using Python/Node server)

### Initial Setup

1. **Database**: Run your SQL scripts to create tables and stored procedures
2. **Admin User**: Create an admin user in the database to access admin features
3. **Start Exploring**: Open the homepage and begin browsing books!

---

## Project Structure

```
BookCircle/
│
├── Backend/                         # Backend (ASP.NET Core 6.0)
│   ├── Controllers/                 # API Controllers (6 files)
│   │   ├── UsersController.cs       # User authentication, wishlist
│   │   ├── BooksController.cs       # Book CRUD operations
│   │   ├── AuthorsController.cs     # Author management
│   │   ├── booksRatingController.cs # Rating system
│   │   ├── QuizsController.cs       # Quiz generation
│   │   └── PurchaseFromUserController.cs  # Book trading
│   │
│   ├── BL/                          # Business Logic Layer (7 files)
│   │   ├── Users.cs                 # User model and operations
│   │   ├── Book.cs                  # Book model and operations
│   │   ├── Author.cs                # Author model
│   │   ├── bookRating.cs            # Rating model
│   │   ├── PurchaseFromUser.cs      # Purchase request model
│   │   ├── QuizManager.cs           # Quiz management
│   │   └── QuizQuestion.cs          # Quiz question model
│   │
│   ├── DAL/                         # Data Access Layer
│   │   └── DBservices.cs            # Database operations (2,515 lines)
│   │                                # Handles all 40+ stored procedures
│   │
│   ├── appsettings.json             # Configuration & connection strings
│   ├── Program.cs                   # Application entry point
│   └── Backend.csproj               # Project configuration
│
└── Frontend/                        # Frontend (JavaScript)
    ├── HtmlPages/                   # UI Pages (13 files)
    │   ├── HomePage.html            # Main landing page
    │   ├── loginForm.html           # User login modal
    │   ├── registerForm.html        # User registration modal
    │   ├── myLibrary.html           # Personal library management
    │   ├── bookDetails.html         # Book details view
    │   ├── authors.html             # Authors directory
    │   ├── Quizes.html              # Quiz interface
    │   ├── admin.html               # Admin dashboard
    │   ├── userBooks.html           # User's books for trading
    │   ├── insertNewBook.html       # Add new book form (admin)
    │   └── ...
    │
    ├── Scripts/                     # JavaScript (13 files)
    │   ├── ajaxCalls.js             # Central AJAX handler
    │   ├── header.js                # Navigation & auth logic
    │   ├── HomePage.js              # Homepage functionality
    │   ├── myLibrary.js             # Library management
    │   ├── bookDetails.js           # Book details logic
    │   ├── admin.js                 # Admin operations (DataTables, CRUD)
    │   ├── authors.js               # Authors page with book display
    │   └── ...
    │
    ├── css/                         # Stylesheets (11 files)
    │   ├── design-system.css        # Apple-inspired design tokens
    │   ├── header.css               # Navigation & active states
    │   ├── HomePage.css             # Homepage specific styles
    │   ├── booksCards.css           # Book card components
    │   ├── myLibrary.css            # Library page styles
    │   ├── admin.css                # Admin dashboard modern design
    │   └── ...
    │
    └── images/                      # Static assets
        └── bookIcon.png             # Logo icon
```

---

## API Overview

### Base URL
```
https://localhost:7028/api
```

### Main Endpoints

#### Users API (`/api/Users`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/login` | Authenticate user |
| POST | `/register` | Register new user |
| GET | `/getAllUsers` | Get all users (admin) |
| GET | `/GetBooksWishList/{userId}` | Get user's wishlist |
| POST | `/PostToMyWishList/{userId}/{bookId}` | Add book to wishlist |
| PUT | `/UpdateHaveReadStatus/{userId}/{bookId}/{status}` | Update read status |
| DELETE | `/DeleteBookFromWishlist/{userId}/{bookId}` | Remove from wishlist |
| GET | `/HasUserReadBook/{userId}/{bookId}` | Check if user read book |
| GET | `/getAllUsersBooksFromLibrary` | Get all users' library stats |

#### Books API (`/api/Books`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all books |
| GET | `/GetBookByID{bookID}` | Get specific book |
| GET | `/GetAllBooksDescription{bookID}` | Get book description |
| GET | `/GetAllBooksThatUsersRead{userID}` | Get user's read books |
| POST | `/insertNewBook` | Add new book (admin) |
| PUT | `/{id}` | Update book (admin) |
| PUT | `/UpdateIsBookAvailable/{bookId}` | Update availability |

#### Authors API (`/api/Authors`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all authors |
| GET | `/GetBooksByAuthor/{authorID}` | Get books by author |
| GET | `/GetAuthorAppearanceCount` | Get author statistics |
| POST | `/insertNewAuthor` | Add new author (admin) |
| POST | `/updateAuthorsAndBooksTable` | Rebuild relationships |

#### Ratings API (`/api/booksRating`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/getBookRating/{bookId}` | Get average rating |
| GET | `/GetTopRatedBooks` | Get top-rated books |
| POST | `/rateBook` | Rate a book |

#### Quiz API (`/api/Quizs`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/CreateQuestion/{userId}` | Generate quiz questions |
| GET | `/GetQuestions/{userId}?numberOfQuestions={n}` | Get quiz |
| DELETE | `/DeleteQuestions/{userId}` | Delete quiz questions |

#### Purchase/Trading API (`/api/PurchaseFromUser`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/createPurchaseRequest` | Create purchase request |
| GET | `/getOwnerByBookId/{bookId}` | Get book owner |
| GET | `/getPurchaseRequestStatus/{bookId}/{buyerID}` | Get request status |
| GET | `/getPurchaseRequestsByOwnerId/{ownerId}` | Get incoming requests |
| GET | `/GetApprovedBooksByBuyerId/{buyerId}` | Get approved purchases |
| PUT | `/UpdateStatus/{buyerId}/{ownerId}/{bookId}` | Update request status |
| DELETE | `/DeleteBuyerRequest/{buyerId}/{ownerId}/{bookId}` | Cancel request |

### API Documentation

For complete API documentation with request/response examples, visit the **Swagger UI** at:
```
https://localhost:7028/swagger
```

### Sample Requests

**Login:**
```javascript
POST /api/Users/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}

// Response
{
  "id": 1,
  "name": "John Doe",
  "email": "user@example.com",
  "isAdmin": false,
  "isActive": true
}
```

**Rate Book:**
```javascript
POST /api/booksRating/rateBook
Content-Type: application/json

{
  "bookId": 1,
  "userId": 5,
  "rating": 4
}
```

---

## Database Schema

### Core Tables

| Table | Description |
|-------|-------------|
| **Users** | User accounts (ID, Name, Email, Password, IsAdmin, IsActive) |
| **Books** | Book catalog (ID, Title, Authors, Publisher, Description, Price, IsEbook, IsActive) |
| **Authors** | Author profiles (ID, Name, Gender, Nationality, DateOfBirth) |
| **WishList** | User's book collections (UserID, BookID, HaveRead) |
| **BookRatings** | User ratings (UserID, BookID, Rating) |
| **PurchaseRequests** | Book trade requests (BuyerID, OwnerID, BookID, Status) |
| **QuizQuestions** | Generated quiz questions (UserID, BookID, Question, Answers) |

### Stored Procedures

The application uses **40+ stored procedures** for all database operations, organized by functionality:

- **User Management**: `SP_UserLoginValidation`, `SP_UserRegister`, `SP_GetAllUsers`
- **Book Operations**: `SP_GetAllBooks`, `SP_GetBookById`, `SP_InsertNewBook`, `SP_UpdateBookById`
- **Wishlist**: `SP_InsertBookToWishList`, `SP_DeleteBookFromWishList`, `SP_UpdateHaveReadStatus`
- **Authors**: `SP_GetAllAuthors`, `SP_InsertNewAuthor`, `SP_GetBooksByAuthorID`
- **Ratings**: `SP_AddOrUpdateBookRating`, `SP_GetBookRating`, `SP_GetTopRatedBooks`
- **Purchase System**: `SP_CreatePurchaseRequest`, `SP_UpdatePurchaseRequestStatus`, `SP_GetPurchaseRequestsByOwnerId`
- **Quiz Generation**: `SP_GetQuizQuestions2`, `SP_CallAllQuestionsProcedure`, `SP_DeleteQuizQuestionsByUser`

### Database Setup

1. Create a new database in SQL Server
2. Run the schema creation scripts to create all tables
3. Execute all stored procedure scripts
4. Seed initial data (optional - admin user, sample books)
5. Update connection string in `appsettings.json`

---

## Frontend Pages

### Public Pages
- **HomePage.html** - Browse catalog with top-rated books and search filters
- **bookDetails.html** - View detailed book information and ratings
- **authors.html** - Browse author profiles and their books
- **loginForm.html** - User login (popup)
- **registerForm.html** - User registration (popup)

### Authenticated User Pages
- **myLibrary.html** - Manage personal library, track read books
- **Quizes.html** - Take auto-generated quizzes from your library
- **userBooks.html** - View books available for trading from other users
- **additions.html** - Manage incoming/outgoing purchase requests

### Admin Pages
- **admin.html** - Admin dashboard with DataTables for book management
- **insertNewBook.html** - Form to add new books to the catalog

### Navigation & State Management

- **Shared Header**: All pages include a common header with navigation (`header.js`)
- **Session Management**: LocalStorage stores logged-in user data
- **Role-Based UI**: Admin features visible only to admin users
- **Page Routing**: Traditional multi-page application with query parameters

---

## User Roles

### Public (Not Authenticated)
- Browse books and authors
- View book details and ratings
- Access login/register pages

### Registered User
- All public access features
- Add/remove books from personal library
- Mark books as read/unread
- Rate books (1-5 stars)
- Generate and take quizzes
- Purchase books from other users
- Manage purchase requests

### Admin
- All registered user features
- Access admin dashboard
- CRUD operations on books
- Add new authors
- View user statistics
- Manage book availability
- View all users and their libraries

---

## Development

### Setting Up Development Environment

**Backend:**
```bash
cd Backend
dotnet watch run  # Hot reload enabled
```

**Frontend:**
- Use VS Code with Live Server extension for auto-refresh
- Open browser DevTools (F12) to monitor AJAX calls

### Adding New Features

**Backend (New API Endpoint):**
1. Create/Update BL class with business logic
2. Add DAL method in `DBservices.cs` to call stored procedure
3. Create controller method with appropriate HTTP verb attribute
4. Test in Swagger UI

**Frontend (New Page):**
1. Create HTML page in `HtmlPages/`
2. Create corresponding JavaScript file in `Scripts/`
3. Add CSS file in `css/` if needed
4. Include shared header and `ajaxCalls.js`
5. Test in browser

### Common Issues

**CORS Errors:**
- Ensure backend CORS is configured: `app.UseCors(policy => policy.AllowAnyOrigin()...)`
- Check that frontend is making requests to correct backend URL

**API 404 Errors:**
- Verify controller route attribute matches request URL
- Ensure backend is running
- Check HTTP method (GET/POST/PUT/DELETE)

**Login Not Persisting:**
- Check that `localStorage.setItem('loggedUser', ...)` is called after successful login
- Verify browser allows localStorage (check privacy settings)

**Database Connection Fails:**
- Test SQL Server connectivity
- Verify connection string in `appsettings.json`
- Check firewall and SQL Server authentication mode

---

## Security Considerations

### Current Implementation

**Note**: This is a learning/demonstration project. For production use, implement the following security measures:

**Known Security Limitations:**
- Passwords stored in plain text (not hashed)
- No JWT/token-based authentication
- Permissive CORS policy (allows all origins)
- Client-side only authorization checks
- Database credentials in `appsettings.json`

### Recommendations for Production

1. **Password Security**: Use BCrypt or ASP.NET Core Identity for password hashing
2. **Authentication**: Implement JWT tokens instead of localStorage-only sessions
3. **Authorization**: Add `[Authorize]` attributes to protected endpoints
4. **CORS**: Restrict to specific origins: `.WithOrigins("https://yourdomain.com")`
5. **Input Validation**: Add Data Annotations and ModelState validation
6. **HTTPS**: Enforce HTTPS in production
7. **Secrets Management**: Use Azure Key Vault or environment variables for sensitive data
8. **SQL Injection**: Continue using parameterized stored procedures (already implemented ✓)

---

## Contributing

Contributions are welcome! Here's how to get started:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/YourFeature`)
3. **Commit** your changes (`git commit -m 'Add YourFeature'`)
4. **Push** to the branch (`git push origin feature/YourFeature`)
5. **Open** a Pull Request

### Guidelines
- Follow existing code style conventions
- Test your changes thoroughly
- Update documentation if needed
- One feature per pull request

### Reporting Issues
Found a bug or have a suggestion? Please [open an issue](../../issues) with:
- Clear description of the problem
- Steps to reproduce
- Expected vs actual behavior
- Environment details (OS, browser, .NET version)

---

## Future Enhancements

**High Priority:**
- [ ] Implement JWT authentication
- [ ] Add password hashing (BCrypt)
- [ ] Add async/await to database operations
- [ ] Implement proper error logging

**Medium Priority:**
- [ ] Add pagination to book lists
- [ ] Implement loading spinners for async operations
- [ ] Create responsive mobile design
- [ ] Add book cover upload functionality
- [ ] Advanced search filters (genre, year, price range)

**Low Priority:**
- [ ] Social sharing of books
- [ ] Reading progress tracker
- [ ] Book recommendations engine
- [ ] Export library to PDF/CSV
- [ ] Email notifications for purchase requests
- [ ] Dark mode theme

---

## License

This project is available for educational purposes. Please add an appropriate license (MIT, Apache 2.0, etc.) as needed.

---

## Contact & Support

**Project Repository:** [github.com/username/BookCircle](https://github.com/username/BookCircle)

**For Support:**
- Report bugs via [GitHub Issues](https://github.com/username/BookCircle/issues)
- Ask questions in [GitHub Discussions](https://github.com/username/BookCircle/discussions)

*Note: Replace `username` with your GitHub username*

---

## Acknowledgments

Built with:
- [ASP.NET Core](https://dotnet.microsoft.com/apps/aspnet) - Backend framework
- [Bootstrap](https://getbootstrap.com/) - UI components
- [jQuery](https://jquery.com/) - DOM manipulation
- [SweetAlert2](https://sweetalert2.github.io/) - Beautiful alerts
- [DataTables](https://datatables.net/) - Interactive tables
- [Font Awesome](https://fontawesome.com/) - Icons

---

<div align="center">

**Made for book lovers and learners**

[Back to Top](#bookcircle---community-book-sharing-platform)

</div>
