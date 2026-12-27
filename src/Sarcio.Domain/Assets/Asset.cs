using Sarcio.Domain.Common;

namespace Sarcio.Domain.Assets;

/// <summary>
/// A machine or other piece of shop equipment that requests can be raised against.
/// People call these "equipment"; in code they are assets, after the asset tag that identifies them.
/// </summary>
/// <remarks>Adding, editing, retiring and deleting come in later stories.</remarks>
public sealed class Asset
{
    public const int NameMaxLength = 100;

    /// <summary>The longest location, manufacturer, model or serial number.</summary>
    public const int DetailMaxLength = 100;

    public const int NotesMaxLength = 2000;

    /// <summary>Creates an active asset.</summary>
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
    {
        var errors = new ValidationErrors();
        var tagText = errors.Required(assetTag, AssetTag.MaxLength, "Asset tag");
        AssetTag.TryParse(tagText, out var tag);
        // Blank or too long already has its message; anything else that doesn't parse has the wrong characters.
        if (tag is null && tagText.Length is > 0 and <= AssetTag.MaxLength)
        {
            errors.Add(nameof(assetTag), "Asset tag can only use letters, digits and dashes, and must start with a letter or digit.");
        }

        var details = Validate(errors, name, category, location, manufacturer, model, serialNumber, notes);
        errors.ThrowIfAny();

        Id = Guid.NewGuid();
        AssetTag = tag!;
        Name = details.Name;
        Category = details.Category;
        Location = details.Location;
        Manufacturer = details.Manufacturer;
        Model = details.Model;
        SerialNumber = details.SerialNumber;
        Notes = details.Notes;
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

    /// <summary>Checks every value except the tag, which never changes.</summary>
    private static ValidDetails Validate(
        ValidationErrors errors,
        string? name,
        AssetCategory category,
        string? location,
        string? manufacturer,
        string? model,
        string? serialNumber,
        string? notes)
    {
        var details = new ValidDetails(
            errors.Required(name, NameMaxLength, "Name"),
            category,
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
