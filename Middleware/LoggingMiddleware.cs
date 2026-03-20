namespace UserApp.Middleware;

public class LoggingMiddleware {
    private readonly RequestDelegate _next;

    public LoggingMiddleware(RequestDelegate next) {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context) {
        // Logic: Log the request method and path
        Console.WriteLine($"[LOG] {DateTime.Now}: {context.Request.Method} {context.Request.Path}");
        await _next(context);
    }
}