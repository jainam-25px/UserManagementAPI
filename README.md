# ASP.NET Core User Management API

A lightweight and professional ASP.NET Core Web API for managing users with full CRUD functionality. Built with minimal APIs, custom logging middleware, and comprehensive data validation to ensure clean, maintainable, and production-ready code.

---

## Features

### CRUD Endpoints
- **GET /users** – Retrieve all users in the system
- **GET /users/{id}** – Retrieve a specific user by ID
- **POST /users** – Create a new user with validation
- **PUT /users/{id}** – Update an existing user
- **DELETE /users/{id}** – Delete a user by ID

### Additional Features
- **Swagger UI Integration** – Interactive API documentation available at project root
- **RESTful Design** – Standard HTTP status codes (200, 201, 400, 404, 500)
- **In-Memory Data Storage** – Fast development and testing environment
- **Custom Logging Middleware** – Tracks all incoming requests and responses

---

## Middleware & Validation

### Custom Logging Middleware
The `LoggingMiddleware` captures and logs all HTTP requests and responses:
- Logs request path, HTTP method, and request body
- Tracks response status codes
- Measures request processing time
- Enables real-time debugging and monitoring

**Location:** `UserApp/Middleware/LoggingMiddleware.cs`

### Data Validation
The API implements robust server-side validation for all user data:
- **Name Field** – Required and cannot be empty
- **Email Field** – Must contain an "@" symbol (basic email validation)
- Returns `400 Bad Request` with descriptive error messages when validation fails
- Automatic ID assignment based on the highest existing ID

**Validation Example:**
```
POST /users
{
  "name": "John Doe",
  "email": "john@example.com"
}

// Response on invalid data:
400 Bad Request
"Invalid Data: Name is required and Email must contain @"
```

---

## Copilot Integration

GitHub Copilot was leveraged throughout this project to:
- **Debug API Endpoints** – Identify edge cases in CRUD operations (null checks, missing IDs, duplicate handling)
- **Optimize Middleware Logic** – Streamline request/response logging for better performance and reduced overhead
- **Validate Error Handling** – Ensure proper HTTP status codes and meaningful error messages
- **Code Refactoring** – Improve code clarity and maintainability using best practices
- **Test Scenarios** – Generate cURL examples and Postman collection suggestions

---

## How to Run the Project

### Prerequisites
- [.NET SDK 6.0+](https://dotnet.microsoft.com/en-us/download) installed on your machine
- A terminal or command prompt

### Steps

1. **Navigate to the project directory:**
   ```bash
   cd UserManagementAPI\UserApp
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access the API:**
   - Swagger UI: `http://localhost:5000` (default)
   - You'll see the exact URL in the console output

---

## Testing the API

### Using cURL

**Get all users:**
```bash
curl http://localhost:5000/users
```

**Create a new user:**
```bash
curl -X POST http://localhost:5000/users \
  -H "Content-Type: application/json" \
  -d "{\"name\":\"John Doe\",\"email\":\"john@example.com\"}"
```

**Update a user:**
```bash
curl -X PUT http://localhost:5000/users/1 \
  -H "Content-Type: application/json" \
  -d "{\"name\":\"Jane Doe\",\"email\":\"jane@example.com\"}"
```

**Delete a user:**
```bash
curl -X DELETE http://localhost:5000/users/1
```

### Using Swagger UI
1. Start the application
2. Open `http://localhost:5000` in your browser
3. Click on each endpoint to view details and test directly from the UI

---

## Project Structure

```
UserManagementAPI/
├── UserApp/
│   ├── Models/
│   │   └── User.cs                 (User data model)
│   ├── Middleware/
│   │   └── LoggingMiddleware.cs     (Custom logging middleware)
│   ├── Program.cs                   (Application entry point & endpoints)
│   └── UserApp.csproj
└── README.md
```

---

## Response Examples

### Success Response (GET /users)
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john@example.com"
  },
  {
    "id": 2,
    "name": "Jane Smith",
    "email": "jane@example.com"
  }
]
```

### Error Response (Invalid Data)
```json
"Invalid Data: Name is required and Email must contain @"
```

### Success Response (DELETE)
```json
{
  "message": "User with ID 1 has been deleted successfully."
}
```

---

## Future Enhancements

- Add database persistence (SQL Server, PostgreSQL, etc.)
- Implement authentication and authorization (JWT tokens)
- Add role-based access control (RBAC)
- Implement pagination for large user lists
- Add unit and integration tests
- Deploy to cloud (Azure, AWS, etc.)

---

## License

Open source. Feel free to use and modify as needed.

---

## Support

For issues or questions, refer to the [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/).
