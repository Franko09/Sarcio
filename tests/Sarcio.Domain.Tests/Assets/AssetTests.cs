using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Common;

namespace Sarcio.Domain.Tests.Assets;

public sealed class AssetTests
{
    private static Asset Create(string? assetTag = "PRS-03", string? name = "Press 3", AssetCategory category = AssetCategory.Press) =>
        new(assetTag, name, category, "Press Shop", "Amada", "HFE 220", "AM-23-1102", null);

    private static Task<Asset> CreateAsync(
        FakeAssetRepository assets, string? assetTag = "PRS-04", string? name = "Press 4", AssetCategory? category = AssetCategory.Press) =>
        Asset.CreateAsync(assets, assetTag, name, category, " Press Shop ", "Amada", null, " ", "New in 2026.", TestContext.Current.CancellationToken);

    [Fact]
    public void Constructor_ShouldCreateActiveAssetWithTrimmedValues_WhenValuesAreValid()
    {
        var asset = new Asset(" prs-03 ", " Press 3 ", AssetCategory.Press, " Press Shop ", " ", null, " AM-23-1102 ", "  ");

        Assert.Equal("PRS-03", asset.AssetTag.Value);
        Assert.Equal("Press 3", asset.Name);
        Assert.Equal(AssetCategory.Press, asset.Category);
        Assert.Equal("Press Shop", asset.Location);
        Assert.Null(asset.Manufacturer);
        Assert.Null(asset.Model);
        Assert.Equal("AM-23-1102", asset.SerialNumber);
        Assert.Null(asset.Notes);
        Assert.Equal(AssetStatus.Active, asset.Status);
        Assert.Null(asset.RetiredAt);
    }

    [Fact]
    public void Constructor_ShouldRefuseEveryMissingValue_WhenRequiredValuesAreBlank() =>
        ValidationAssert.Fails(
            () => Create(assetTag: " ", name: null),
            ("assetTag", "Asset tag is required."),
            ("name", "Name is required."));

    [Theory]
    [InlineData("PRS 03")]
    [InlineData("-PRS")]
    public void Constructor_ShouldRefuse_WhenTagHasWrongCharacters(string assetTag) =>
        ValidationAssert.Fails(
            () => Create(assetTag),
            ("assetTag", "Asset tag can only use letters, digits and dashes, and must start with a letter or digit."));

    [Fact]
    public void Constructor_ShouldGiveOneMessage_WhenTagIsTooLong() =>
        ValidationAssert.Fails(
            () => Create(new string('A', AssetTag.MaxLength + 1)),
            ("assetTag", "Asset tag can't be longer than 20 characters."));

    [Fact]
    public void Constructor_ShouldRefuse_WhenValuesAreTooLong()
    {
        var tooLong = new string('x', Asset.DetailMaxLength + 1);

        ValidationAssert.Fails(
            () => new Asset("PRS-03", new string('n', Asset.NameMaxLength + 1), AssetCategory.Press, tooLong, tooLong, tooLong, tooLong, new string('x', Asset.NotesMaxLength + 1)),
            ("name", "Name can't be longer than 100 characters."),
            ("location", "Location can't be longer than 100 characters."),
            ("manufacturer", "Manufacturer can't be longer than 100 characters."),
            ("model", "Model can't be longer than 100 characters."),
            ("serialNumber", "Serial number can't be longer than 100 characters."),
            ("notes", "Notes can't be longer than 2000 characters."));
    }

    [Fact]
    public void Constructor_ShouldRefuse_WhenCategoryIsNotDefined() =>
        ValidationAssert.Fails(() => Create(category: (AssetCategory)99), ("category", "Choose a category."));

    [Fact]
    public async Task CreateAsync_ShouldCreateActiveAssetWithTrimmedValues_WhenTagIsFree()
    {
        var asset = await CreateAsync(new FakeAssetRepository("PRS-03"), assetTag: " prs-04 ");

        Assert.Equal("PRS-04", asset.AssetTag.Value);
        Assert.Equal("Press 4", asset.Name);
        Assert.Equal(AssetCategory.Press, asset.Category);
        Assert.Equal("Press Shop", asset.Location);
        Assert.Equal("Amada", asset.Manufacturer);
        Assert.Null(asset.Model);
        Assert.Null(asset.SerialNumber);
        Assert.Equal("New in 2026.", asset.Notes);
        Assert.Equal(AssetStatus.Active, asset.Status);
    }

    [Fact]
    public async Task CreateAsync_ShouldNotAddToRepository_WhenTagIsFree()
    {
        var assets = new FakeAssetRepository();

        await CreateAsync(assets);

        Assert.Empty(await assets.GetAllAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("PRS-03")]
    [InlineData(" prs-03 ")]
    public Task CreateAsync_ShouldRefuseTag_WhenAnotherAssetUsesIt(string assetTag) =>
        ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeAssetRepository("PRS-03"), assetTag),
            ("assetTag", "PRS-03 is already used."));

    [Fact]
    public Task CreateAsync_ShouldReportUsedTagWithOtherErrors_WhenSeveralRulesAreBroken() =>
        ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeAssetRepository("PRS-03"), "PRS-03", name: " ", category: null),
            ("assetTag", "PRS-03 is already used."),
            ("name", "Name is required."),
            ("category", "Choose a category."));

    [Theory]
    [InlineData(" ")]
    [InlineData("PRS 03")]
    public async Task CreateAsync_ShouldNotLookUpTag_WhenTagIsInvalid(string assetTag)
    {
        var assets = new FakeAssetRepository();

        await Assert.ThrowsAsync<DomainValidationException>(() => CreateAsync(assets, assetTag));

        Assert.Equal(0, assets.TagLookups);
    }

    [Fact]
    public Task CreateAsync_ShouldRefuseCategory_WhenItIsNotANamedValue() =>
        ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeAssetRepository(), category: (AssetCategory)99),
            ("category", "Choose a category."));

    [Fact]
    public void UpdateDetails_ShouldReplaceDetailsWithTrimmedValues_WhenValuesAreValid()
    {
        var asset = Create();

        asset.UpdateDetails(" Press 3B ", AssetCategory.Other, " Press Shop East ", " ", "HFE 220", null, " Rebuilt in 2026. ");

        Assert.Equal("Press 3B", asset.Name);
        Assert.Equal(AssetCategory.Other, asset.Category);
        Assert.Equal("Press Shop East", asset.Location);
        Assert.Null(asset.Manufacturer);
        Assert.Equal("HFE 220", asset.Model);
        Assert.Null(asset.SerialNumber);
        Assert.Equal("Rebuilt in 2026.", asset.Notes);
    }

    [Fact]
    public void UpdateDetails_ShouldKeepTag_WhenDetailsChange()
    {
        var asset = Create();

        asset.UpdateDetails("Press 3B", AssetCategory.Press, null, null, null, null, null);

        Assert.Equal("PRS-03", asset.AssetTag.Value);
    }

    [Fact]
    public void UpdateDetails_ShouldRefuseEveryBrokenRule_WhenValuesAreInvalid() =>
        ValidationAssert.Fails(
            () => Create().UpdateDetails(" ", null, null, new string('x', Asset.DetailMaxLength + 1), null, null, null),
            ("name", "Name is required."),
            ("category", "Choose a category."),
            ("manufacturer", "Manufacturer can't be longer than 100 characters."));

    [Fact]
    public void UpdateDetails_ShouldChangeNothing_WhenAValueIsInvalid()
    {
        var asset = Create();

        Assert.Throws<DomainValidationException>(
            () => asset.UpdateDetails("Press 3B", null, "Elsewhere", null, null, null, null));

        Assert.Equal("Press 3", asset.Name);
        Assert.Equal("Press Shop", asset.Location);
    }

    [Fact]
    public void Retire_ShouldSetRetiredAt_WhenAssetIsActive()
    {
        var asset = Create();
        var now = new DateTimeOffset(2026, 12, 28, 9, 0, 0, TimeSpan.Zero);

        asset.Retire(now);

        Assert.Equal(AssetStatus.Retired, asset.Status);
        Assert.Equal(now, asset.RetiredAt);
    }

    [Fact]
    public void Retire_ShouldThrowConflict_WhenAssetIsAlreadyRetired()
    {
        var asset = Create();
        var first = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        asset.Retire(first);

        var exception = Assert.Throws<ConflictException>(() => asset.Retire(first.AddDays(1)));

        Assert.Equal("PRS-03 is already retired.", exception.Message);
        Assert.Equal(first, asset.RetiredAt);
    }

    [Fact]
    public void Reactivate_ShouldPutAssetBackInUse_WhenAssetIsRetired()
    {
        var asset = Create();
        asset.Retire(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));

        asset.Reactivate();

        Assert.Equal(AssetStatus.Active, asset.Status);
        Assert.Null(asset.RetiredAt);
    }

    [Fact]
    public void Reactivate_ShouldThrowConflict_WhenAssetIsInUse()
    {
        var exception = Assert.Throws<ConflictException>(() => Create().Reactivate());

        Assert.Equal("Equipment can't be reactivated", exception.Title);
        Assert.Equal("PRS-03 is already in use.", exception.Message);
    }

    [Fact]
    public void EnsureCanBeDeleted_ShouldAllow_WhenNoRequestUsesAsset() =>
        Create().EnsureCanBeDeleted(0);

    [Theory]
    [InlineData(1, "PRS-03 has 1 request. Retire it instead.")]
    [InlineData(3, "PRS-03 has 3 requests. Retire it instead.")]
    public void EnsureCanBeDeleted_ShouldThrowConflictSayingRetire_WhenRequestsUseAsset(int requestCount, string message)
    {
        var exception = Assert.Throws<ConflictException>(() => Create().EnsureCanBeDeleted(requestCount));

        Assert.Equal("Equipment can't be deleted", exception.Title);
        Assert.Equal(message, exception.Message);
        Assert.Equal(ConflictException.InUseCode, exception.Code);
    }
}
