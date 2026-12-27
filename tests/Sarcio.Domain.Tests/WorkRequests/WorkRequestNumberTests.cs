using Sarcio.Domain.WorkRequests;

namespace Sarcio.Domain.Tests.WorkRequests;

public sealed class WorkRequestNumberTests
{
    [Theory]
    [InlineData("WR-1042", 1042)]
    [InlineData("wr-7", 7)]
    public void TryParse_ShouldReadNumber_WhenTextHasPrefixInAnyCase(string text, int expected)
    {
        Assert.True(WorkRequestNumber.TryParse(text, out var number));
        Assert.Equal(expected, number.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1042")]
    [InlineData("WR-")]
    [InlineData("WR-0")]
    [InlineData("WR--5")]
    [InlineData("WR-+5")]
    [InlineData("WR- 5")]
    [InlineData("WR-12a")]
    [InlineData("XX-1042")]
    public void TryParse_ShouldReturnFalse_WhenTextIsNotAValidNumber(string? text)
    {
        Assert.False(WorkRequestNumber.TryParse(text, out var number));
        Assert.Null(number);
    }

    [Fact]
    public void ToString_ShouldWritePrefixAndValue_WhenNumberIsValid() => Assert.Equal("WR-1042", new WorkRequestNumber(1042).ToString());

    [Fact]
    public void Equals_ShouldBeTrue_WhenValuesAreTheSame() => Assert.Equal(new WorkRequestNumber(5), new WorkRequestNumber(5));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ShouldThrow_WhenValueIsNotPositive(int value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new WorkRequestNumber(value));
}
