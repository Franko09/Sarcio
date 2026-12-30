using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Common;
using Sarcio.Domain.Users;

namespace Sarcio.Domain.Tests.Users;

public sealed class UserTests
{
    private static Task<User> CreateAsync(
        FakeUserRepository users, string? name = "Dana Roy", UserRole? role = UserRole.Operator, string? email = "dana.roy@sarcio.example") =>
        User.CreateAsync(users, name, role, email, " x220 ", "  ", TestContext.Current.CancellationToken);

    private static readonly DateTimeOffset Now = new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    /// <summary>An active user with an email, given access and, if <paramref name="setUp"/>, set up.</summary>
    private static User WithAccess(bool setUp = true)
    {
        var user = new User("Julie Gagnon", UserRole.Technician, "julie@sarcio.example", null, null);
        user.GiveAccess(Now);
        if (setUp)
        {
            user.CompleteAccessSetup(Now.AddHours(1));
        }

        return user;
    }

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
    public Task UpdateDetailsAsync_ShouldRefuseBlankEmail_WhenUserHasAccess()
    {
        var user = WithAccess(setUp: false);

        return ValidationAssert.FailsAsync(
            () => user.UpdateDetailsAsync(new FakeUserRepository(), "Julie Gagnon", UserRole.Technician, " ", null, null,
                TestContext.Current.CancellationToken),
            ("email", "Email is required while they have access: it's what they sign in with."));
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldAllowBlankEmail_WhenUserHasNoAccess()
    {
        var user = new User("Julie Gagnon", UserRole.Technician, "julie@sarcio.example", null, null);

        await user.UpdateDetailsAsync(new FakeUserRepository(), "Julie Gagnon", UserRole.Technician, "", null, null,
            TestContext.Current.CancellationToken);

        Assert.Null(user.Email);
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
    public void Deactivate_ShouldRemoveAccess_WhenUserCanSignIn()
    {
        var user = WithAccess();

        user.Deactivate(Now.AddDays(1));

        Assert.Equal(UserAccess.None, user.Access);
        Assert.Null(user.AccessGivenAt);
        Assert.Null(user.AccessSetUpAt);
        Assert.False(user.CanSignIn);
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
    public void Reactivate_ShouldNotGiveAccessBack_WhenUserHadAccessBeforeDeactivating()
    {
        var user = WithAccess();
        user.Deactivate(Now.AddDays(1));

        user.Reactivate();

        Assert.Equal(UserAccess.None, user.Access);
        Assert.False(user.CanSignIn);
    }

    [Fact]
    public void GiveAccess_ShouldMakeAccessPending_WhenUserIsActiveWithEmail()
    {
        var user = new User("Julie Gagnon", UserRole.Technician, "julie@sarcio.example", null, null);

        user.GiveAccess(Now);

        Assert.Equal(UserAccess.Pending, user.Access);
        Assert.Equal(Now, user.AccessGivenAt);
        Assert.Null(user.AccessSetUpAt);
        Assert.False(user.CanSignIn);
    }

    [Fact]
    public void GiveAccess_ShouldStartOverAndStopSignIn_WhenUserCanAlreadySignIn()
    {
        var user = WithAccess();
        var later = Now.AddDays(3);

        user.GiveAccess(later);

        Assert.Equal(UserAccess.Pending, user.Access);
        Assert.Equal(later, user.AccessGivenAt);
        Assert.Null(user.AccessSetUpAt);
        Assert.False(user.CanSignIn);
    }

    [Fact]
    public void GiveAccess_ShouldRefuse_WhenUserIsDeactivated()
    {
        var user = new User("Julie Gagnon", UserRole.Technician, "julie@sarcio.example", null, null);
        user.Deactivate(Now);

        var conflict = Assert.Throws<ConflictException>(() => user.GiveAccess(Now));

        Assert.Equal("Julie Gagnon is deactivated. Reactivate them first.", conflict.Message);
        Assert.Equal(UserAccess.None, user.Access);
    }

    [Fact]
    public void GiveAccess_ShouldRefuse_WhenUserHasNoEmail()
    {
        var user = new User("Luc Pelletier", UserRole.Operator, null, null, null);

        var conflict = Assert.Throws<ConflictException>(() => user.GiveAccess(Now));

        Assert.Equal("Luc Pelletier has no email. Add one first: it's what they sign in with.", conflict.Message);
        Assert.Equal(UserAccess.None, user.Access);
    }

    [Fact]
    public void CompleteAccessSetup_ShouldLetUserSignIn_WhenAccessIsPending()
    {
        var user = WithAccess(setUp: false);
        var setUpAt = Now.AddHours(2);

        user.CompleteAccessSetup(setUpAt);

        Assert.Equal(UserAccess.Active, user.Access);
        Assert.Equal(setUpAt, user.AccessSetUpAt);
        Assert.True(user.CanSignIn);
    }

    [Fact]
    public void CompleteAccessSetup_ShouldRefuse_WhenUserHasNoAccess()
    {
        var user = new User("Julie Gagnon", UserRole.Technician, "julie@sarcio.example", null, null);

        var conflict = Assert.Throws<ConflictException>(() => user.CompleteAccessSetup(Now));

        Assert.Equal("Julie Gagnon doesn't have access to Sarcio.", conflict.Message);
        Assert.False(user.CanSignIn);
    }

    [Fact]
    public void RemoveAccess_ShouldStopSignIn_WhenUserCanSignIn()
    {
        var user = WithAccess();

        user.RemoveAccess();

        Assert.Equal(UserAccess.None, user.Access);
        Assert.Null(user.AccessGivenAt);
        Assert.Null(user.AccessSetUpAt);
        Assert.False(user.CanSignIn);
    }

    [Fact]
    public void RemoveAccess_ShouldRefuse_WhenUserHasNoAccess()
    {
        var user = new User("Julie Gagnon", UserRole.Technician, "julie@sarcio.example", null, null);

        var conflict = Assert.Throws<ConflictException>(user.RemoveAccess);

        Assert.Equal("Julie Gagnon doesn't have access to Sarcio.", conflict.Message);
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
