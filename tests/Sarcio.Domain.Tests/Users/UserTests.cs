using Sarcio.Domain.Tests.Common;
using Sarcio.Domain.Users;

namespace Sarcio.Domain.Tests.Users;

public sealed class UserTests
{
    [Fact]
    public void Constructor_ShouldCreateActiveUserWithTrimmedValues_WhenValuesAreValid()
    {
        var user = new User(" Julie Gagnon ", UserRole.Technician, " julie@sarcio.example ", " x310 ", " Maintenance ");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("Julie Gagnon", user.Name);
        Assert.Equal(UserRole.Technician, user.Role);
        Assert.Equal("julie@sarcio.example", user.Email);
        Assert.Equal("x310", user.Phone);
        Assert.Equal("Maintenance", user.Team);
        Assert.Equal(UserStatus.Active, user.Status);
        Assert.Null(user.DeactivatedAt);
    }

    [Fact]
    public void Constructor_ShouldStoreNull_WhenOptionalValuesAreBlank()
    {
        var user = new User("Luc Pelletier", UserRole.Operator, "  ", "", null);

        Assert.Null(user.Email);
        Assert.Null(user.Phone);
        Assert.Null(user.Team);
    }

    [Fact]
    public void Constructor_ShouldRefuseEveryBrokenRule_WhenValuesAreInvalid() =>
        ValidationAssert.Fails(
            () => new User(" ", (UserRole)99, "not an email", null, null),
            ("name", "Name is required."),
            ("role", "Choose a role."),
            ("email", "Enter an email like name@example.com."));

    [Theory]
    [InlineData("dana@example")]
    [InlineData("@example.com")]
    [InlineData("dana roy@example.com")]
    [InlineData("dana@@example.com")]
    public void Constructor_ShouldRefuseEmail_WhenItDoesNotLookLikeAnEmail(string email) =>
        ValidationAssert.Fails(
            () => new User("Dana Roy", UserRole.Operator, email, null, null),
            ("email", "Enter an email like name@example.com."));

    [Fact]
    public void Constructor_ShouldRefuse_WhenValuesAreTooLong() =>
        ValidationAssert.Fails(
            () => new User(
                new string('n', User.NameMaxLength + 1),
                UserRole.Operator,
                new string('e', User.EmailMaxLength - 11) + "@example.com",
                new string('p', User.PhoneMaxLength + 1),
                new string('t', User.TeamMaxLength + 1)),
            ("name", "Name can't be longer than 100 characters."),
            ("email", "Email can't be longer than 254 characters."),
            ("phone", "Phone can't be longer than 30 characters."),
            ("team", "Team can't be longer than 50 characters."));

    [Fact]
    public void Constructor_ShouldAccept_WhenValuesAreAtLengthLimits()
    {
        var email = new string('e', User.EmailMaxLength - 12) + "@example.com";

        var user = new User(
            new string('n', User.NameMaxLength), UserRole.Supervisor, email,
            new string('p', User.PhoneMaxLength), new string('t', User.TeamMaxLength));

        Assert.Equal(User.EmailMaxLength, user.Email!.Length);
    }
}
