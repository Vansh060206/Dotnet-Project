using Microsoft.AspNetCore.Mvc;

public static class ErrorResponseHelper
{
    public static IActionResult ToActionResult(
        OperationResult result,
        HttpContext context)
    {
        int statusCode = result.ErrorType switch
        {
            ErrorType.Validation => 400,
            ErrorType.NotFound => 404,
            ErrorType.Conflict => 409,
            ErrorType.Unauthorized => 401,
            ErrorType.Forbidden => 403,
            _ => 500
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,

            Title = result.ErrorType switch
            {
                ErrorType.Validation => "Validation failed",
                ErrorType.NotFound => "Not Found",
                ErrorType.Conflict => "Conflict",
                ErrorType.Unauthorized => "Unauthorized",
                ErrorType.Forbidden => "Forbidden",
                _ => "Internal Server Error"
            },

            Detail = statusCode == 500
                ? "An unexpected error occurred."
                : result.message,

            Instance = context.Request.Path.ToString()
        };

        problem.Extensions["correlationId"] =
            context.Items["CorrelationId"]
            ?? context.TraceIdentifier;

        var response = new ObjectResult(problem)
        {
            StatusCode = statusCode
        };

        response.ContentTypes.Add(
            "application/problem+json"
        );

        return response;
    }
}
