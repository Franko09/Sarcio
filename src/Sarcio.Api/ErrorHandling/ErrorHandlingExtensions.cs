namespace Sarcio.Api.ErrorHandling;

/// <summary>Makes every API error an application/problem+json answer.</summary>
public static class ErrorHandlingExtensions
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            // The answers of the sign-in checks have no body of their own; say what to do in plain words.
            context.ProblemDetails.Detail ??= context.ProblemDetails.Status switch
            {
                StatusCodes.Status401Unauthorized => "Sign in to continue.",
                StatusCodes.Status403Forbidden => "You don't have permission to do this.",
                _ => null,
            };
        });
        services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

        // Unreadable requests throw in every environment, not only in Development, so they are answered the same way.
        services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
        return services;
    }

    /// <summary>Answers exceptions, and error statuses without a body (e.g. an unknown route), as Problem Details.</summary>
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app) =>
        app.UseExceptionHandler().UseStatusCodePages();
}
