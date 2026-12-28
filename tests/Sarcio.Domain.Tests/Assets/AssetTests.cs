using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Common;

namespace Sarcio.Domain.Tests.Assets;

public sealed class AssetTests
{
    private static Asset Create(string? assetTag = "PRS-03", string? name = "Press 3", AssetCategory category = AssetCategory.Press) =>
        new(assetTag, name, category, "Press Shop", "Amada", "HFE 220", "AM-23-1102", null);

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

    private static Task<Asset> RegisterAsync(
        FakeAssetRepository assets, string? assetTag = "PRS-04", string? name = "Press 4", AssetCategory? category = AssetCategory.Press) =>
        Asset.RegisterAsync(assets, assetTag, name, category, " Press Shop ", "Amada", null, " ", "New in 2026.", TestContext.Current.CancellationToken);

    [Fact]
    public async Task RegisterAsync_ShouldCreateActiveAssetWithTrimmedValues_WhenTagIsFree()
    {
        var asset = await RegisterAsync(new FakeAssetRepository("PRS-03"), assetTag: " prs-04 ");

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
    public async Task RegisterAsync_ShouldNotAddToRepository_WhenTagIsFree()
    {
        var assets = new FakeAssetRepository();

        await RegisterAsync(assets);

        Assert.Empty(await assets.GetAllAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("PRS-03")]
    [InlineData(" prs-03 ")]
    public Task RegisterAsync_ShouldRefuseTag_WhenAnotherAssetUsesIt(string assetTag) =>
        ValidationAssert.FailsAsync(
            () => RegisterAsync(new FakeAssetRepository("PRS-03"), assetTag),
            ("assetTag", "PRS-03 is already used."));

    [Fact]
    public Task RegisterAsync_ShouldReportUsedTagWithOtherErrors_WhenSeveralRulesAreBroken() =>
        ValidationAssert.FailsAsync(
            () => RegisterAsync(new FakeAssetRepository("PRS-03"), "PRS-03", name: " ", category: null),
            ("assetTag", "PRS-03 is already used."),
            ("name", "Name is required."),
            ("category", "Choose a category."));

    [Theory]
    [InlineData(" ")]
    [InlineData("PRS 03")]
    public async Task RegisterAsync_ShouldNotLookUpTag_WhenTagIsInvalid(string assetTag)
    {
        var assets = new FakeAssetRepository();

        await Assert.ThrowsAsync<DomainValidationException>(() => RegisterAsync(assets, assetTag));

        Assert.Equal(0, assets.TagLookups);
    }

    [Fact]
    public Task RegisterAsync_ShouldRefuseCategory_WhenItIsNotANamedValue() =>
        ValidationAssert.FailsAsync(
            () => RegisterAsync(new FakeAssetRepository(), category: (AssetCategory)99),
            ("category", "Choose a category."));
}
