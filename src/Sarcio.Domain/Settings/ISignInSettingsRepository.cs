namespace Sarcio.Domain.Settings;

/// <summary>Where the one <see cref="SignInSettings"/> record is kept.</summary>
public interface ISignInSettingsRepository
{
    /// <summary>The settings, for reading.</summary>
    Task<SignInSettings> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>The settings, tracked for a change.</summary>
    /// <param name="expectedVersion">
    /// The version a person's change was made from; null for a change that follows from another, such as a
    /// role being deleted.
    /// </param>
    /// <remarks>Saving refuses the change (<see cref="Common.ConcurrencyConflictException"/>) if someone saved them since.</remarks>
    Task<SignInSettings> GetForUpdateAsync(byte[]? expectedVersion, CancellationToken cancellationToken = default);
}
