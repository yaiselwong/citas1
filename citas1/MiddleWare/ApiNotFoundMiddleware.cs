namespace citas1.MiddleWare
{
    using Citas1.Shared.Response;
    using Microsoft.AspNetCore.Http;
    using System.Net;
    using System.Text.Json;

    public class ApiNotFoundMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiNotFoundMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            // Solo manejar errores de API
            if (!context.Request.Path.StartsWithSegments("/api"))
                return;

            if (context.Response.HasStarted)
                return;

            ApiErrorResponse? error = context.Response.StatusCode switch
            {
                (int)HttpStatusCode.NotFound => new ApiErrorResponse
                {
                    Status = 404,
                    Title = "Endpoint no encontrado",
                    Detail = $"La ruta '{context.Request.Path}' no existe."
                },

                (int)HttpStatusCode.MethodNotAllowed => new ApiErrorResponse
                {
                    Status = 405,
                    Title = "Método no permitido",
                    Detail = $"El método HTTP '{context.Request.Method}' no está permitido en esta ruta."
                },

                _ => null
            };

            if (error is null)
                return;

            context.Response.ContentType = "application/json";

            var json = JsonSerializer.Serialize(error);
            await context.Response.WriteAsync(json);
        }
    }
}
