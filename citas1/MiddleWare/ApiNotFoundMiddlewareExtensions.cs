namespace citas1.MiddleWare
{
    public static class ApiNotFoundMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ApiNotFoundMiddleware>();
        }
    }
}
