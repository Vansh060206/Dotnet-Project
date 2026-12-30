public class MaintenanceMiddleware
{
    private readonly RequestDelegate _next;

    private readonly IConfiguration _configuration;

    public MaintenanceMiddleware(
        RequestDelegate next,
        IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        bool isMaintenanceMode =
            _configuration.GetValue<bool>("MaintenanceMode");

        if (isMaintenanceMode)
        {
            context.Response.StatusCode = 503;

            await context.Response.WriteAsJsonAsync(new
            {
                message = "FlowDesk is under maintenance"
            });

            return;
        }

        await _next(context);
    }
}
