// 1. Imports FIRST
using UserApp.Models;
using UserApp.Middleware;

// 2. Declaration SECOND (This line MUST be before you use 'builder')
var builder = WebApplication.CreateBuilder(args);

// 3. Configuration THIRD
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. Build the App FOURTH
var app = builder.Build();

// 5. Middleware and Swagger FIFTH
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty; 
});

app.UseMiddleware<LoggingMiddleware>();

// 6. Data and Endpoints LAST
List<User> users = new List<User>();
// --- (5pts) CRUD ENDPOINTS ---

// 1. GET: Fetch all users
app.MapGet("/users", () => Results.Ok(users));

// 2. POST: Create a new user (with 5pts Validation)
app.MapPost("/users", (User user) => {
    if (string.IsNullOrEmpty(user.Name) || !user.Email.Contains("@")) {
        return Results.BadRequest("Invalid Data: Name is required and Email must contain @");
    }
    user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
    users.Add(user);
    return Results.Created($"/users/{user.Id}", user);
});

// 3. PUT: Update an existing user
app.MapPut("/users/{id}", (int id, User updatedUser) => {
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return Results.NotFound();
    
    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    return Results.NoContent();
});

// 4. DELETE: Remove a user by ID
app.MapDelete("/users/{id}", (int id) => {
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null) return Results.NotFound();

    users.Remove(user);
    return Results.Ok(new { message = $"User with ID {id} has been deleted successfully." });
});

app.Run();