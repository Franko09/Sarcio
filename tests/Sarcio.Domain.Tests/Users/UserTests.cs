using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Common;
using Sarcio.Domain.Users;

namespace Sarcio.Domain.Tests.Users;

public sealed class UserTests
{
    private static Task<User> CreateAsync(
        FakeUserRepository users, string? name = "Dana Roy", UserRole? role = UserRole.Operator, string? email = "dana.roy@sarcio.example") =>
        User.CreateAsync(users, name, role, email, " x220 ", "  ", TestContext.Current.CancellationToken);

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
    [InlineData("sophie.roy@sarcio..example")]
    [InlineData(".dana@example.com")]
    [InlineData("dana.@example.com")]
    [InlineData("dana..roy@example.com")]
    [InlineData("dana@-example.com")]
    [InlineData("dana@example-.com")]
    [InlineData("dana@example.c")]
    [InlineData("dana@example.123")]
    [InlineData("dana@example.com.")]
    [InlineData("dana@.example.com")]
    [InlineData("dana@exa_mple.com")]
    [InlineData("éric@example.com")]
    public void Constructor_ShouldRefuseEmail_WhenItDoesNotLookLikeAnEmail(string email) =>
        ValidationAssert.Fails(
            () => new User("Dana Roy", UserRole.Operator, email, null, null),
            ("email", "Enter an email like name@example.com."));

    [Theory]
    [InlineData("dana.roy+maint@sarcio.example")]
    [InlineData("o'brien@example.co")]
    [InlineData("DANA@Sarcio.Example")]
    [InlineData("dana_roy@sub-domain.example.ca")]
    public void Constructor_ShouldAcceptEmail_WhenItIsWellFormed(string email)
    {
        var user = new User("Dana Roy", UserRole.Operator, email, null, null);

        Assert.Equal(email, user.Email);
    }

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

    [Fact]
    public async Task CreateAsync_ShouldCreateActiveUserWithTrimmedValues_WhenEmailIsFree()
    {
        var user = await CreateAsync(new FakeUserRepository("julie@sarcio.example"), name: " Dana Roy ", email: " dana.roy@sarcio.example ");

        Assert.Equal("Dana Roy", user.Name);
        Assert.Equal(UserRole.Operator, user.Role);
        Assert.Equal("dana.roy@sarcio.example", user.Email);
        Assert.Equal("x220", user.Phone);
        Assert.Null(user.Team);
        Assert.Equal(UserStatus.Active, user.Status);
    }

    [Fact]
    public async Task CreateAsync_ShouldNotAddToRepository_WhenValuesAreValid()
    {
        var users = new FakeUserRepository();

        await CreateAsync(users);

        Assert.Empty(await users.GetAllAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("julie@sarcio.example")]
    [InlineData(" JULIE@Sarcio.Example ")]
    public Task CreateAsync_ShouldRefuseEmail_WhenAnotherUserHasIt(string email) =>
        ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeUserRepository("julie@sarcio.example"), email: email),
            ("email", $"{email.Trim()} is already used by another user."));

    [Fact]
    public Task CreateAsync_ShouldReportUsedEmailWithOtherErrors_WhenSeveralRulesAreBroken() =>
        ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeUserRepository("julie@sarcio.example"), name: " ", role: null, email: "julie@sarcio.example"),
            ("name", "Name is required."),
            ("role", "Choose a role."),
            ("email", "julie@sarcio.example is already used by another user."));

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("not an email")]
    public async Task CreateAsync_ShouldNotLookUpEmail_WhenEmailIsMissingOrMalformed(string? email)
    {
        var users = new FakeUserRepository();

        try
        {
            await CreateAsync(users, email: email);
        }
        catch (DomainValidationException)
        {
            // A malformed email is refused; only the lookup matters here.
        }

        Assert.Equal(0, users.EmailLookups);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldReplaceDetailsWithTrimmedValues_WhenValuesAreValid()
    {
        var users = new FakeUserRepository("julie@sarcio.example");
        var user = users.Get("julie@sarcio.example");

        await user.UpdateDetailsAsync(users, " Julie Gagnon-Roy ", UserRole.Supervisor, " julie.roy@sarcio.example ", " ", " Day shift ", TestContext.Current.CancellationToken);

        Assert.Equal("Julie Gagnon-Roy", user.Name);
        Assert.Equal(UserRole.Supervisor, user.Role);
        Assert.Equal("julie.roy@sarcio.example", user.Email);
        Assert.Null(user.Phone);
        Assert.Equal("Day shift", user.Team);
    }

    [Theory]
    [InlineData("julie@sarcio.example")]
    [InlineData("JULIE@sarcio.example")]
    public async Task UpdateDetailsAsync_ShouldKeepTheirOwnEmailWithoutLookup_WhenEmailIsUnchanged(string email)
    {
        var users = new FakeUserRepository("julie@sarcio.example");
        var user = users.Get("julie@sarcio.example");

        await user.UpdateDetailsAsync(users, "Julie", UserRole.Technician, email, null, null, TestContext.Current.CancellationToken);

        Assert.Equal(email, user.Email);
        Assert.Equal(0, users.EmailLookups);
    }

    [Fact]
    public Task UpdateDetailsAsync_ShouldRefuseEmail_WhenAnotherUserHasIt()
    {
        var users = new FakeUserRepository("julie@sarcio.example", "kevin@sarcio.example");

        return ValidationAssert.FailsAsync(
            () => users.Get("julie@sarcio.example").UpdateDetailsAsync(
                users, "Julie", UserRole.Technician, "Kevin@sarcio.example", null, null, TestContext.Current.CancellationToken),
            ("email", "Kevin@sarcio.example is already used by another user."));
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldChangeNothing_WhenAValueIsInvalid()
    {
        var users = new FakeUserRepository("julie@sarcio.example");
        var user = users.Get("julie@sarcio.example");

        await Assert.ThrowsAsync<DomainValidationException>(() => user.UpdateDetailsAsync(
            users, "Julie Roy", (UserRole)99, "julie.roy@sarcio.example", null, "Day shift", TestContext.Current.CancellationToken));

        Assert.Equal("Existing", user.Name);
        Assert.Equal(UserRole.Operator, user.Role);
        Assert.Equal("julie@sarcio.example", user.Email);
        Assert.Null(user.Team);
    }

    [Fact]
    public void Deactivate_ShouldSetDeactivatedAt_WhenUserIsActive()
    {
        var user = new User("Dana Roy", UserRole.Operator, null, null, null);
        var now = new DateTimeOffset(2026, 12, 29, 9, 0, 0, TimeSpan.Zero);

        user.Deactivate(now);

        Assert.Equal(now, user.DeactivatedAt);
        Assert.Equal(UserStatus.Deactivated, user.Status);
    }

    [Fact]
    public void Deactivate_ShouldRefuseAndKeepDate_WhenUserIsAlreadyDeactivated()
    {
        var user = new User("Dana Roy", UserRole.Operator, null, null, null);
        var first = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        user.Deactivate(first);

        var conflict = Assert.Throws<ConflictException>(() => user.Deactivate(first.AddDays(1)));

        Assert.Equal("Dana Roy is already deactivated.", conflict.Message);
        Assert.Equal(first, user.DeactivatedAt);
    }

    [Fact]
    public void Reactivate_ShouldClearDeactivatedAt_WhenUserIsDeactivated()
    {
        var user = new User("Dana Roy", UserRole.Operator, null, null, null);
        user.Deactivate(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));

        user.Reactivate();

        Assert.Null(user.DeactivatedAt);
        Assert.Equal(UserStatus.Active, user.Status);
    }

    [Fact]
    public void Reactivate_ShouldRefuse_WhenUserIsActive()
    {
        var user = new User("Dana Roy", UserRole.Operator, null, null, null);

        var conflict = Assert.Throws<ConflictException>(user.Reactivate);

        Assert.Equal("Dana Roy is already active.", conflict.Message);
    }

    [Fact]
    public void EnsureCanBeDeleted_ShouldAllow_WhenNoRequestNamesUser()
    {
        var user = new User("Dana Roy", UserRole.Operator, null, null, null);

        user.EnsureCanBeDeleted(0);
    }

    [Theory]
    [InlineData(1, "Dana Roy is on 1 request. Deactivate them instead.")]
    [InlineData(3, "Dana Roy is on 3 requests. Deactivate them instead.")]
    public void EnsureCanBeDeleted_ShouldRefuseWithInUseCode_WhenRequestsNameUser(int requestCount, string message)
    {
        var user = new User("Dana Roy", UserRole.Operator, null, null, null);

        var conflict = Assert.Throws<ConflictException>(() => user.EnsureCanBeDeleted(requestCount));

        Assert.Equal(message, conflict.Message);
        Assert.Equal(ConflictException.InUseCode, conflict.Code);
    }
}
