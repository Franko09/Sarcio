using Sarcio.Api.ErrorHandling;

namespace Sarcio.Api.Endpoints;

/// <summary>A request body that changes something, carrying the version the user saw.</summary>
public interface IVersionedBody
{
    byte[]? Version { get; }
}

/// <summary>
/// Refuses a change that comes without the version the user saw (400), before the handler runs, so a
/// lost update can always be detected. Added with <see cref="RequireVersionExtensions.RequireVersion"/>.
/// </summary>
internal sealed class RequireVersionFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (context.Arguments.OfType<IVersionedBody>().Any(body => body.Version is null))
        {
            return TypedResults.ValidationProblem(
                new Dictionary<string, string[]> { ["version"] = [ValidationMessages.VersionMissing] });
        }

        return await next(context);
    }
}

public static class RequireVersionExtensions
{
    /// <summary>Answers 400 when the body's version is missing; see <see cref="RequireVersionFilter"/>.</summary>
    public static RouteHandlerBuilder RequireVersion(this RouteHandlerBuilder builder) =>
        builder.AddEndpointFilter<RequireVersionFilter>().ProducesValidationProblem();

    /// <summary>The body's version, which <see cref="RequireVersion"/> has already checked.</summary>
    /// <exception cref="InvalidOperationException">The endpoint was mapped without <see cref="RequireVersion"/>.</exception>
    public static byte[] CheckedVersion(this IVersionedBody body) =>
        body.Version ?? throw new InvalidOperationException("Map this endpoint with RequireVersion().");
}
