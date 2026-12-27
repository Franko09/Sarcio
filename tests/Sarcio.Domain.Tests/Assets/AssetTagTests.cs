using Sarcio.Domain.Assets;

namespace Sarcio.Domain.Tests.Assets;

public sealed class AssetTagTests
{
    [Theory]
    [InlineData("PRS-03", "PRS-03")]
    [InlineData("  cnc-m1 ", "CNC-M1")]
    [InlineData("7", "7")]
    [InlineData("ABCDEFGHIJ-123456789", "ABCDEFGHIJ-123456789")]
    public void TryParse_ShouldTrimAndUpperCase_WhenTextIsValid(string text, string expected)
    {
        Assert.True(AssetTag.TryParse(text, out var tag));
        Assert.Equal(expected, tag.Value);
        Assert.Equal(expected, tag.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("-PRS")]
    [InlineData("PRS 03")]
    [InlineData("PRS_03")]
    [InlineData("PRÉ-01")]
    [InlineData("ABCDEFGHIJ-1234567890")]
    public void TryParse_ShouldReturnFalse_WhenTextIsNotAValidTag(string? text)
    {
        Assert.False(AssetTag.TryParse(text, out var tag));
        Assert.Null(tag);
    }

    [Fact]
    public void Equals_ShouldBeTrue_WhenTagsDifferOnlyInCase() =>
        Assert.Equal(AssetTag.Parse("prs-03"), AssetTag.Parse("PRS-03"));

    [Fact]
    public void Parse_ShouldThrow_WhenTextIsNotAValidTag() => Assert.Throws<ArgumentException>(() => AssetTag.Parse("no good"));
}
