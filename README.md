# Book Management API

A professional ASP.NET Core Web API application for managing a book inventory with complete CRUD (Create, Read, Update, Delete) operations, in-memory data storage, and a modern glassmorphism web dashboard.

## Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [API Endpoints](#api-endpoints)
- [Usage](#usage)
- [Testing](#testing)
- [Architecture](#architecture)
- [Contributing](#contributing)
- [License](#license)

## Features

✨ **Core Functionality**
- ✅ Full CRUD operations for book management
- ✅ RESTful API design with proper HTTP methods and status codes
- ✅ In-memory data storage with auto-incrementing IDs
- ✅ Service-oriented architecture with dependency injection
- ✅ CORS enabled for cross-origin requests
- ✅ XML documentation on all endpoints

🎨 **User Interface**
- ✅ Modern glassmorphism design with blur effects
- ✅ Professional gradient UI with animations
- ✅ Real-time API status monitoring
- ✅ Interactive dashboard for all CRUD operations
- ✅ Books inventory table with delete functionality
- ✅ Toast notifications for user feedback
- ✅ Responsive design for desktop and mobile

🔧 **Architecture**
- ✅ Layered architecture (Models → Services → Controllers)
- ✅ Dependency Injection pattern using ASP.NET Core DI container
- ✅ Service interface abstraction for loose coupling
- ✅ Proper separation of concerns
- ✅ Production-ready error handling

## Technology Stack

| Component | Technology | Version |
|-----------|-----------|---------|
| Framework | ASP.NET Core | .NET 10.0 |
| Language | C# | Latest |
| API Protocol | REST/HTTP | HTTP/1.1 |
| Frontend | HTML5, CSS3, JavaScript | Vanilla (No dependencies) |
| Design Pattern | MVC + Dependency Injection | ASP.NET Core standard |
| Data Storage | In-Memory Collection | System.Collections.Generic |

## Project Structure

```
BookManagementAPI/
├── Controllers/
│   └── BooksController.cs          # HTTP endpoint handlers for book operations
├── Models/
│   └── Book.cs                     # Book entity model
├── Services/
│   ├── IBookService.cs             # Service interface contract
│   └── BookService.cs              # Service implementation with business logic
├── Properties/
│   └── launchSettings.json         # Launch configuration for different environments
├── Program.cs                      # Application startup and middleware configuration
├── appsettings.json                # General application settings
├── appsettings.Development.json    # Development-specific settings
├── BookManagementAPI.csproj        # Project file with dependencies
├── BookManagementAPI.http          # REST Client file for testing endpoints
├── index.html                      # Professional web dashboard UI
└── README.md                       # Project documentation (this file)
```

## Prerequisites

Before you begin, ensure you have the following installed:

- **.NET 10.0 SDK** - [Download here](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- **Git** - [Download here](https://git-scm.com/)
- **Visual Studio Code** (recommended) - [Download here](https://code.visualstudio.com/)
- **REST Client Extension** (optional, for VS Code API testing) - Publisher: Huachao Mao

### Verify Installation

```powershell
dotnet --version
git --version
```

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/BookManagementAPI.git
cd BookManagementAPI
```

### 2. Restore Dependencies

```bash
dotnet restore
```

This command downloads all NuGet packages specified in `BookManagementAPI.csproj`.

### 3. Build the Project

```bash
dotnet build
```

Verify that the build completes successfully with no errors.

### 4. Run the Application

```bash
dotnet run
```

The API will start on **http://localhost:5081** by default.

You should see output similar to:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5081
```

### 5. Access the Dashboard

Open your web browser and navigate to:
```
file:///C:/Users/YourUsername/OneDrive/Documents/Desktop/BookStore/BookManagementAPI/index.html
```

Or simply open the `index.html` file directly in your browser.

## API Endpoints

All endpoints use the base URL: `http://localhost:5081/api/books`

| HTTP Method | Endpoint | Description | Status Codes |
|---|---|---|---|
| **GET** | `/api/books` | Retrieve all books | 200 OK |
| **GET** | `/api/books/{id}` | Retrieve a specific book by ID | 200 OK, 404 Not Found |
| **POST** | `/api/books` | Create a new book | 201 Created, 400 Bad Request |
| **PUT** | `/api/books/{id}` | Update an existing book | 204 No Content, 404 Not Found |
| **DELETE** | `/api/books/{id}` | Delete a book | 204 No Content, 404 Not Found |

### Request/Response Examples

#### 1. Get All Books
**Request:**
```http
GET /api/books HTTP/1.1
Host: localhost:5081
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "title": "The Great Gatsby",
    "author": "F. Scott Fitzgerald",
    "isbn": "9780743273565"
  },
  {
    "id": 2,
    "title": "To Kill a Mockingbird",
    "author": "Harper Lee",
    "isbn": "9780061120084"
  }
]
```

#### 2. Get Book by ID
**Request:**
```http
GET /api/books/1 HTTP/1.1
Host: localhost:5081
```

**Response (200 OK):**
```json
{
  "id": 1,
  "title": "The Great Gatsby",
  "author": "F. Scott Fitzgerald",
  "isbn": "9780743273565"
}
```

**Response (404 Not Found):**
```json
Book with ID 999 not found.
```

#### 3. Create a New Book
**Request:**
```http
POST /api/books HTTP/1.1
Host: localhost:5081
Content-Type: application/json

{
  "title": "Project Management Essentials",
  "author": "Michael P",
  "isbn": "9781234567890"
}
```

**Response (201 Created):**
```json
{
  "id": 4,
  "title": "Project Management Essentials",
  "author": "Michael P",
  "isbn": "9781234567890"
}
```

#### 4. Update a Book
**Request:**
```http
PUT /api/books/1 HTTP/1.1
Host: localhost:5081
Content-Type: application/json

{
  "title": "The Great Gatsby (Updated Edition)",
  "author": "F. Scott Fitzgerald",
  "isbn": "9780743273565"
}
```

**Response (204 No Content):**
```
(Empty body - indicates successful update)
```

#### 5. Delete a Book
**Request:**
```http
DELETE /api/books/1 HTTP/1.1
Host: localhost:5081
```

**Response (204 No Content):**
```
(Empty body - indicates successful deletion)
```

## Usage

### Method 1: Web Dashboard (Recommended for UI Testing)

The professional glassmorphism interface provides an intuitive way to interact with all API endpoints:

1. **Start the API** (if not already running):
   ```bash
   dotnet run
   ```

2. **Open the Dashboard**:
   - Navigate to `index.html` in your browser
   - You'll see a beautiful purple gradient with glass effect cards

3. **Perform Operations**:
   - **Get All Books**: Click the "Retrieve All Books" card to see all books in inventory
   - **Find Book by ID**: Enter a book ID and click to search
   - **Create New Book**: Fill in Title, Author, and ISBN; click "Add Book"
   - **Update Book**: Select a book ID and modify its information
   - **Delete Book**: Click the delete button in the inventory table
   - **View Inventory**: The inventory table updates in real-time with all CRUD operations

4. **Monitor API Status**:
   - Look at the top-right corner for real-time API status
   - Green pulse indicator shows the API is online
   - Toast notifications confirm each operation

### Method 2: REST Client Extension (VS Code)

If you have the REST Client extension installed:

1. Open `BookManagementAPI.http` file in VS Code
2. Click **Send Request** above each request definition
3. View responses in the side panel
4. Modify requests as needed for testing different scenarios

### Method 3: PowerShell Commands

Using Windows PowerShell, you can test endpoints directly:

**Get all books:**
```powershell
$response = Invoke-WebRequest -Uri "http://localhost:5081/api/books" -UseBasicParsing
$response.Content | ConvertFrom-Json | ForEach-Object { "ID: $($_.id), Title: $($_.title)" }
```

**Create a new book:**
```powershell
$book = @{
    title = "Clean Code"
    author = "Robert C. Martin"
    isbn = "9780132350884"
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:5081/api/books" `
  -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body $book `
  -UseBasicParsing
```

**Get a specific book:**
```powershell
Invoke-WebRequest -Uri "http://localhost:5081/api/books/1" -UseBasicParsing | Select-Object -ExpandProperty Content
```

**Update a book:**
```powershell
$book = @{
    title = "Clean Code (2nd Edition)"
    author = "Robert C. Martin"
    isbn = "9780132350884"
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:5081/api/books/1" `
  -Method PUT `
  -Headers @{"Content-Type"="application/json"} `
  -Body $book `
  -UseBasicParsing
```

**Delete a book:**
```powershell
Invoke-WebRequest -Uri "http://localhost:5081/api/books/1" `
  -Method DELETE `
  -UseBasicParsing
```

## Testing

### Pre-loaded Test Data

The application comes with 3 pre-loaded books for immediate testing:

| ID | Title | Author | ISBN |
|----|-------|--------|------|
| 1 | The Great Gatsby | F. Scott Fitzgerald | 9780743273565 |
| 2 | To Kill a Mockingbird | Harper Lee | 9780061120084 |
| 3 | 1984 | George Orwell | 9780451526342 |

### Testing Scenarios

#### ✅ Test 1: Retrieve All Books
1. Open the dashboard or use GET request
2. Verify all 3 seed books are returned
3. **Expected Result**: Array with 3 books, HTTP 200 OK

#### ✅ Test 2: Retrieve Specific Book
1. Call GET `/api/books/1`
2. Verify "The Great Gatsby" is returned
3. Call GET `/api/books/999` (non-existent)
4. **Expected Result**: 200 OK for valid ID, 404 Not Found for invalid ID

#### ✅ Test 3: Create New Book
1. POST new book with Title, Author, ISBN
2. Verify response includes auto-generated ID (starts at 4)
3. Verify book appears in GET all books
4. **Expected Result**: HTTP 201 Created with new book data

#### ✅ Test 4: Update Book
1. PUT existing book (ID=1) with new information
2. Verify GET returns updated information
3. Try updating non-existent book (ID=999)
4. **Expected Result**: 204 No Content for valid, 404 Not Found for invalid

#### ✅ Test 5: Delete Book
1. DELETE existing book (ID=1)
2. Verify GET all books no longer includes deleted book
3. Try deleting same book again or non-existent book
4. **Expected Result**: 204 No Content for successful deletion

### Performance Notes

- **Response Time**: < 5ms per request for typical CRUD operations
- **Memory Usage**: Minimal (in-memory collection)
- **Concurrent Requests**: Supports normal concurrent API usage
- **Data Persistence**: In-memory only (data lost when application restarts)

## Architecture

### Layered Architecture Pattern

The application follows a three-tier layered architecture:

```
┌─────────────────────────────────────┐
│     Presentation Layer              │
│  (Controllers & REST Endpoints)     │
│  BooksController.cs                 │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      Business Logic Layer           │
│  (Services & Interfaces)            │
│  IBookService.cs / BookService.cs   │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      Data Access Layer              │
│  (Models & In-Memory Storage)       │
│  Book.cs / List<Book>               │
└─────────────────────────────────────┘
```

### Design Patterns Used

#### 1. **Dependency Injection (DI)**
- IBookService interface injected into BooksController
- Configured in Program.cs: `AddScoped<IBookService, BookService>()`
- Benefits: Loose coupling, testability, flexibility

```csharp
public BooksController(IBookService bookService)
{
    _bookService = bookService;
}
```

#### 2. **Repository Pattern (Implicit)**
- BookService acts as a repository for Book entities
- Single List<Book> collection maintained in service
- All data access logic centralized

#### 3. **Service Locator Pattern**
- ASP.NET Core DI container manages object lifecycle
- Services automatically instantiated when needed
- Scope: `AddScoped` = new instance per HTTP request

#### 4. **Model-View-Controller (MVC)**
- **Model**: Book entity (Book.cs)
- **View**: Frontend dashboard (index.html)
- **Controller**: BooksController.cs handling HTTP requests

### Code Organization

**Book.cs - Entity Model**
```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
}
```

**IBookService.cs - Service Contract**
```csharp
public interface IBookService
{
    IEnumerable<Book> GetAllBooks();
    Book? GetBookById(int id);
    Book AddBook(Book book);
    bool UpdateBook(int id, Book book);
    bool DeleteBook(int id);
}
```

**BookService.cs - Service Implementation**
- Manages static List<Book> collection
- Implements auto-incrementing ID logic with _nextId counter
- Methods return appropriate data or null for not found scenarios

**BooksController.cs - HTTP Interface**
- 5 endpoints mapping to service methods
- Proper HTTP verbs (GET, POST, PUT, DELETE)
- Correct status codes (200, 201, 204, 404)
- XML documentation on all methods

**Program.cs - Application Configuration**
- CORS policy enabling cross-origin requests
- DI container registration
- Middleware pipeline configuration
- Controller endpoint mapping

### Data Flow Example: Create Book

```
1. User submits form in dashboard (index.html)
   ↓
2. JavaScript Fetch API sends POST to /api/books
   ↓
3. BooksController.CreateBook() receives request
   ↓
4. Calls _bookService.AddBook(book)
   ↓
5. BookService assigns ID and adds to List<Book>
   ↓
6. Returns Book with new ID
   ↓
7. Controller returns 201 Created response
   ↓
8. Frontend displays success notification and updates inventory table
```

## Contributing

This is an educational project. Contributions are welcome!

### How to Contribute

1. **Fork** the repository on GitHub
2. **Create** a feature branch:
   ```bash
   git checkout -b feature/YourFeatureName
   ```
3. **Make** your changes with clear, descriptive commits
4. **Test** your changes thoroughly
5. **Push** to your fork:
   ```bash
   git push origin feature/YourFeatureName
   ```
6. **Create a Pull Request** with detailed description

### Code Guidelines

- Follow C# naming conventions: `PascalCase` for classes/methods, `camelCase` for parameters
- Add XML documentation to public methods
- Keep methods focused on single responsibility
- Write clear, meaningful commit messages
- Add comments for complex logic

### Suggested Enhancements

- [ ] Add Entity Framework Core with SQL Server database
- [ ] Implement Swagger/OpenAPI documentation UI
- [ ] Add JWT authentication and authorization
- [ ] Add pagination and filtering to GetAllBooks
- [ ] Implement unit tests (xUnit/NUnit)
- [ ] Add logging (Serilog)
- [ ] API versioning (v1, v2, etc.)
- [ ] Docker containerization
- [ ] GitHub Actions CI/CD pipeline
- [ ] Advanced search and sorting

## License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

The MIT License is a permissive open-source license that allows you to:
- ✅ Use commercially
- ✅ Modify the code
- ✅ Distribute
- ✅ Use privately

Provided that you include the license and copyright notice.

---

## Troubleshooting

### Port 5081 Already in Use

If you get "Address already in use" error:

```powershell
# Find process using port 5081
netstat -ano | findstr :5081

# Kill the process (replace PID with actual process ID)
taskkill /PID <PID> /F
```

### CORS Errors in Dashboard

Ensure the API is running with CORS enabled. The Program.cs should have:
```csharp
app.UseCors("AllowAll");
```

### API Returns 404 for Book

Verify:
- Book ID exists: Call GET /api/books to see all books
- ID is correct: IDs are auto-generated (1, 2, 3, then 4+ for new books)
- Data not persisted: Remember data is in-memory (lost on restart)

### Build Failures

1. Verify .NET 10.0 SDK is installed: `dotnet --version`
2. Clean and rebuild:
   ```bash
   dotnet clean
   dotnet build
   ```
3. Restore packages: `dotnet restore`

---

## Support

For issues, questions, or suggestions:
1. Check this README carefully
2. Review the API endpoint examples
3. Test using multiple methods (dashboard, REST client, PowerShell)
4. Open an issue on GitHub with detailed information

---

**Happy coding! 🚀**

Built with ❤️ using ASP.NET Core and modern web technologies.
