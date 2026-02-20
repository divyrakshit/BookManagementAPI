# Contributing to Book Management API

Thank you for your interest in contributing to the Book Management API project!

## Getting Started

1. **Fork the repository** - Click the "Fork" button on the GitHub repository page
2. **Clone your fork** locally:
   ```bash
   git clone https://github.com/YOUR_USERNAME/BookManagementAPI.git
   cd BookManagementAPI
   ```
3. **Add upstream remote** to keep your fork in sync:
   ```bash
   git remote add upstream https://github.com/ORIGINAL_OWNER/BookManagementAPI.git
   ```

## Making Changes

1. **Create a feature branch**:
   ```bash
   git checkout -b feature/YourFeatureName
   ```

2. **Make your changes** while following these guidelines:
   - Use clear, descriptive commit messages
   - Follow C# naming conventions (PascalCase for classes/methods)
   - Add XML documentation to public methods
   - Keep methods focused on single responsibility
   - Test your changes thoroughly

3. **Commit your changes**:
   ```bash
   git add .
   git commit -m "Brief description of changes"
   ```

4. **Push to your fork**:
   ```bash
   git push origin feature/YourFeatureName
   ```

## Submitting a Pull Request

1. **Go to your fork on GitHub**
2. **Click "New Pull Request"**
3. **Select your feature branch** and provide:
   - Clear title describing the change
   - Detailed description of what was changed and why
   - Reference to any related issues (e.g., "Fixes #123")
   - Screenshots if UI changes were made

4. **Wait for review** - Maintainers will review your code and provide feedback

## Code Style Guidelines

### C# Naming Conventions
- **Classes & Methods**: `PascalCase`
  ```csharp
  public class BooksController { }
  public void GetAllBooks() { }
  ```

- **Parameters & Variables**: `camelCase`
  ```csharp
  public void CreateBook(Book newBook) { }
  int bookId = 1;
  ```

- **Constants**: `UPPER_SNAKE_CASE` or `PascalCase`
  ```csharp
  const int MAX_BOOKS = 1000;
  private const string API_BASE_URL = "http://localhost:5081";
  ```

### Documentation
Always add XML documentation to public members:
```csharp
/// <summary>
/// Retrieves all books from the inventory.
/// </summary>
/// <returns>A collection of all Book objects</returns>
[HttpGet]
public IActionResult GetAllBooks()
{
    var books = _bookService.GetAllBooks();
    return Ok(books);
}
```

## Testing Your Contribution

Before submitting a Pull Request:

1. **Build the project**:
   ```bash
   dotnet clean
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```

3. **Test all CRUD operations** using:
   - Web dashboard (index.html)
   - REST Client file (.http)
   - PowerShell commands
   - Postman or cURL

4. **Verify no new issues were introduced**:
   - Check build output for warnings
   - Run the application in Development mode
   - Test edge cases thoroughly

## Areas for Contribution

### High Priority
- [ ] Database integration (Entity Framework Core + SQL Server)
- [ ] Swagger/OpenAPI documentation
- [ ] Unit tests (xUnit or NUnit)
- [ ] Input validation (FluentValidation)

### Medium Priority
- [ ] Pagination and filtering
- [ ] Authentication and authorization (JWT)
- [ ] Logging implementation (Serilog)
- [ ] API versioning

### Nice-to-Have
- [ ] Docker containerization
- [ ] GitHub Actions CI/CD pipeline
- [ ] Advanced search functionality
- [ ] API rate limiting
- [ ] Caching layer (Redis)

## Reporting Issues

If you find a bug:

1. **Check existing issues** to avoid duplicates
2. **Create a new issue** with:
   - Clear, descriptive title
   - Steps to reproduce
   - Expected vs actual behavior
   - Environment details (.NET version, OS, etc.)
   - Screenshots if applicable

## Commit Message Guidelines

Use clear, descriptive commit messages:

**Good:**
```
Add Book search by title feature
Fix null reference exception in UpdateBook method
Refactor BookService to use async/await
```

**Bad:**
```
fixed stuff
update
changes
```

## Staying in Sync

Keep your fork in sync with the main repository:

```bash
# Fetch latest changes from upstream
git fetch upstream

# Merge upstream master into your local master
git checkout master
git merge upstream/master

# Push to your fork
git push origin master
```

## Questions or Need Help?

- Open a Discussion on GitHub
- Create an issue with the "question" label
- Check the README for common issues

## Code of Conduct

Please be respectful and professional in all interactions. This project welcomes contributions from everyone regardless of their experience level.

---

Thank you for helping improve the Book Management API! 🚀
