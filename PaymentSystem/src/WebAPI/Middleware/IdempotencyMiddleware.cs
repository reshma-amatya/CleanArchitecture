
namespace WebAPI.Middleware
{
    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;
 
        public IdempotencyMiddleware(RequestDelegate next)
        {
            _next = next;
        }
 
        //public async Task InvokeAsync(HttpContext context)
        //{
        //    if (context.Request.Method == "POST" && 
        //        !context.Request.Headers.ContainsKey("Idempotency-Key"))
        //    {
        //        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        //        await context.Response.WriteAsync("Idempotency-Key header is required");
        //        return;
        //    }
 
        //    await _next(context);
        //}
    }
}