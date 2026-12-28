using Sarcio.Domain.Common;

namespace Sarcio.Domain.Assets;

/// <summary>
/// A machine or other piece of shop equipment that requests can be raised against.
/// People call these "equipment"; in code they are assets, after the asset tag that identifies them.
/// </summary>
/// <remarks>
/// A new asset is added with <see cref="CreateAsync"/> and corrected with <see cref="UpdateDetails"/>; its tag
/// never changes. It is taken out of use with <see cref="Retire"/> and back with <see cref="Reactivate"/>, and
/// deleted only if no request uses it (<see cref="EnsureCanBeDeleted"/>).
/// </remarks>
public sealed class Asset
{
    public const int NameMaxLength = 100;

    /// <summary>The longest location, manufacturer, model or serial number.</summary>
    public const int DetailMaxLength = 100;

    public const int NotesMaxLength = 2000;

    /// <summary>The <see cref="ConflictException.Code"/> when equipment can't be deleted because requests use it.</summary>
    public const string InUseCode = "in-use";

    /// <summary>Creates an active asset, e.g. for sample data. Use <see cref="CreateAsync"/> to add a new one.</summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public Asset(
        string? assetTag,
        string? name,
        AssetCategory category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes)
        : this(ValidateOrThrow(assetTag, name, category, location, manufacturer, model, serialNumber, notes))
    {
    }

    private Asset((AssetTag Tag, ValidDetails Details) valid)
    {
        Id = Guid.NewGuid();
        AssetTag = valid.Tag;
        Name = valid.Details.Name;
        Category = valid.Details.Category;
        Location = valid.Details.Location;
        Manufacturer = valid.Details.Manufacturer;
        Model = valid.Details.Model;
        SerialNumber = valid.Details.SerialNumber;
        Notes = valid.Details.Notes;
    }

    /// <summary>Used only when loading a saved asset; its values come from storage.</summary>
    private Asset()
    {
        AssetTag = null!;
        Name = null!;
        Version = null!;
    }

    public Guid Id { get; }

    public AssetTag AssetTag { get; }

    public string Name { get; private set; }

    public AssetCategory Category { get; private set; }

    /// <summary>Where it is, e.g. "Assembly Bay". Optional.</summary>
    public string? Location { get; private set; }

    public string? Manufacturer { get; private set; }

    public string? Model { get; private set; }

    public string? SerialNumber { get; private set; }

    public string? Notes { get; private set; }

    /// <summary>When it was retired, or null while it is in use.</summary>
    public DateTimeOffset? RetiredAt { get; private set; }

    public AssetStatus Status => RetiredAt is null ? AssetStatus.Active : AssetStatus.Retired;

    /// <summary>Changes every time it is saved, so an edit to an out-of-date copy can be refused.</summary>
    public byte[] Version { get; private set; } = [];

    /// <summary>
    /// Creates a piece of equipment to add to the register: checks every value and that no other asset has the
    /// tag, and reports all the broken rules together. The caller adds the result to the repository.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule, or the tag is already used.</exception>
    public static async Task<Asset> CreateAsync(
        IAssetRepository assets,
        string? assetTag,
        string? name,
        AssetCategory? category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assets);

        var errors = new ValidationErrors();
        var (tag, details) = ValidateNew(errors, assetTag, name, category, location, manufacturer, model, serialNumber, notes);
        if (tag is not null && await assets.TagExistsAsync(tag, cancellationToken))
        {
            errors.Add(nameof(assetTag), $"{tag} is already used.");
        }

        errors.ThrowIfAny();
        return new Asset((tag!, details));
    }

    /// <summary>Corrects everything but the tag, with the same rules as adding. Retired equipment can be corrected too.</summary>
    /// <exception cref="DomainValidationException">A value breaks a rule; nothing is changed.</exception>
    public void UpdateDetails(
        string? name,
        AssetCategory? category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes)
    {
        var errors = new ValidationErrors();
        var details = Validate(errors, name, category, location, manufacturer, model, serialNumber, notes);
        errors.ThrowIfAny();

        Name = details.Name;
        Category = details.Category;
        Location = details.Location;
        Manufacturer = details.Manufacturer;
        Model = details.Model;
        SerialNumber = details.SerialNumber;
        Notes = details.Notes;
    }

    /// <summary>Takes the equipment out of use. It keeps its data and requests; new requests can't use it.</summary>
    /// <exception cref="ConflictException">It is already retired.</exception>
    public void Retire(DateTimeOffset now)
    {
        if (RetiredAt is not null)
        {
            throw new ConflictException("Equipment can't be retired", $"{AssetTag} is already retired.");
        }

        RetiredAt = now;
    }

    /// <summary>Puts retired equipment back in use, so new requests can use it again.</summary>
    /// <exception cref="ConflictException">It is already in use.</exception>
    public void Reactivate()
    {
        if (RetiredAt is null)
        {
            throw new ConflictException("Equipment can't be reactivated", $"{AssetTag} is already in use.");
        }

        RetiredAt = null;
    }

    /// <summary>
    /// Refuses to delete equipment that requests use, so their history keeps pointing at it.
    /// Equipment no request ever used can go.
    /// </summary>
    /// <param name="requestCount">How many requests, open or finished, use it.</param>
    /// <exception cref="ConflictException">Some request uses it.</exception>
    public void EnsureCanBeDeleted(int requestCount)
    {
        if (requestCount > 0)
        {
            var requests = requestCount == 1 ? "1 request" : $"{requestCount} requests";
            throw new ConflictException(
                "Equipment can't be deleted", $"{AssetTag} has {requests}. Retire it instead.", code: InUseCode);
        }
    }

    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    private static (AssetTag Tag, ValidDetails Details) ValidateOrThrow(
        string? assetTag,
        string? name,
        AssetCategory category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes)
    {
        var errors = new ValidationErrors();
        var (tag, details) = ValidateNew(errors, assetTag, name, category, location, manufacturer, model, serialNumber, notes);
        errors.ThrowIfAny();
        return (tag!, details);
    }

    /// <summary>Checks a new asset's values, the tag included.</summary>
    /// <returns>The parsed tag, or null if it broke a rule; and the other values, trimmed.</returns>
    private static (AssetTag? Tag, ValidDetails Details) ValidateNew(
        ValidationErrors errors,
        string? assetTag,
        string? name,
        AssetCategory? category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes)
    {
        var tagText = errors.Required(assetTag, AssetTag.MaxLength, "Asset tag");
        AssetTag.TryParse(tagText, out var tag);
        // Blank or too long already has its message; anything else that doesn't parse has the wrong characters.
        if (tag is null && tagText.Length is > 0 and <= AssetTag.MaxLength)
        {
            errors.Add(nameof(assetTag), "Asset tag can only use letters, digits and dashes, and must start with a letter or digit.");
        }

        var details = Validate(errors, name, category, location, manufacturer, model, serialNumber, notes);
        return (tag, details);
    }

    /// <summary>Checks every value except the tag, which never changes.</summary>
    private static ValidDetails Validate(
        ValidationErrors errors,
        string? name,
        AssetCategory? category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes)
    {
        var details = new ValidDetails(
            errors.Required(name, NameMaxLength, "Name"),
            category ?? default,
            errors.Optional(location, DetailMaxLength, "Location"),
            errors.Optional(manufacturer, DetailMaxLength, "Manufacturer"),
            errors.Optional(model, DetailMaxLength, "Model"),
            errors.Optional(serialNumber, DetailMaxLength, "Serial number"),
            errors.Optional(notes, NotesMaxLength, "Notes"));
        errors.Defined(category, "Choose a category.");
        return details;
    }

    /// <summary>Values that passed <see cref="Validate"/>, trimmed and ready to store.</summary>
    private sealed record ValidDetails(
        string Name,
        AssetCategory Category,
        string? Location,
        string? Manufacturer,
        string? Model,
        string? SerialNumber,
        string? Notes);
}
