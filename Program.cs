
using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Models;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register OpenAPI services
builder.Services.AddOpenApi();

var app = builder.Build();

// Register custom logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// OpenAPI configuration
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS redirection
app.UseHttpsRedirection();

// In-memory user storage
var users = new List<User>();
var nextId = 1;

// GET: Get all users
app.MapGet("/api/users", () =>
{
    return Results.Ok(users);
});

// GET: Get user by ID
app.MapGet("/api/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user == null)
        return Results.NotFound("User not found");

    return Results.Ok(user);
});

// POST: Create a new user
app.MapPost("/api/users", (User user) =>
{
    var errors = ValidateUser(user);

    if (errors.Count > 0)
        return Results.BadRequest(errors);

    user.Id = nextId++;
    users.Add(user);

    return Results.Created($"/api/users/{user.Id}", user);
});

// PUT: Update existing user
app.MapPut("/api/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user == null)
        return Results.NotFound("User not found");

    var errors = ValidateUser(updatedUser);

    if (errors.Count > 0)
        return Results.BadRequest(errors);

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    user.Age = updatedUser.Age;

    return Results.Ok(user);
});

// DELETE: Delete user
app.MapDelete("/api/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user == null)
        return Results.NotFound("User not found");

    users.Remove(user);

    return Results.Ok("User deleted successfully");
});

// User validation method
static List<string> ValidateUser(User user)
{
    var context = new ValidationContext(user);
    var validationResults = new List<ValidationResult>();

    Validator.TryValidateObject(
        user,
        context,
        validationResults,
        validateAllProperties: true
    );

    return validationResults
        .Select(error => error.ErrorMessage ?? "Invalid user")
        .ToList();
}

// Start application
app.Run();
