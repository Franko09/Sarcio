namespace Sarcio.Api.Users;

/// <summary>A user just given access, with the path of the setup link to send them, e.g. "/setup?user=…&amp;token=…".</summary>
public sealed record AccessGivenResponse(UserResponse User, string SetupPath);
