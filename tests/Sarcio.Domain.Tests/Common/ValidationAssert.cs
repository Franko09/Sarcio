using Sarcio.Domain.Common;

namespace Sarcio.Domain.Tests.Common;

/// <summary>Checks that values were refused with exactly the expected messages.</summary>
internal static class ValidationAssert
{
    /// <summary>Asserts the action fails validation with these messages for these fields, and no others.</summary>
    public static void Fails(Action action, params (string Field, string Message)[] expected)
    {
        var exception = Assert.Throws<DomainValidationException>(action);
        AssertErrors(exception, expected);
    }

    /// <inheritdoc cref="Fails(Action, ValueTuple{string, string}[])"/>
    public static async Task FailsAsync(Func<Task> action, params (string Field, string Message)[] expected)
    {
        var exception = await Assert.ThrowsAsync<DomainValidationException>(action);
        AssertErrors(exception, expected);
    }

    private static void AssertErrors(DomainValidationException exception, (string Field, string Message)[] expected)
    {
        var actual = exception.Errors
            .SelectMany(error => error.Value.Select(message => (error.Key, message)))
            .Order()
            .ToArray();
        Assert.Equal(expected.Order().ToArray(), actual);
    }
}
