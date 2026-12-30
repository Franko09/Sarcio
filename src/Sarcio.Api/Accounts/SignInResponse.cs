namespace Sarcio.Api.Accounts;

/// <summary>How a sign-in went: signed in as <see cref="User"/>, or a code from their authenticator app comes next.</summary>
public sealed record SignInResponse(bool CodeNeeded, CurrentUserResponse? User);
