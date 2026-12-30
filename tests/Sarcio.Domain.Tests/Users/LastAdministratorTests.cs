using Sarcio.Domain.Common;
using Sarcio.Domain.Tests.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Domain.Tests.Users;

public sealed class LastAdministratorTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    /// <summary>A user with the given role who can sign in: active, access given and set up.</summary>
    private static User SignedUp(string name, Guid roleId)
    {
        var user = new User(name, roleId, $"{name.Replace(' ', '.').ToLowerInvariant()}@sarcio.example", null, null);
        user.GiveAccess(Now);
        user.CompleteAccessSetup(Now);
        return user;
    }

    private static Task EnsureAsync(User user, FakeUserRepository users) =>
        LastAdministrator.EnsureOthersRemainAsync(user, users, new FakeRoleRepository(), "deactivated", TestContext.Current.CancellationToken);

    [Fact]
    public async Task EnsureOthersRemainAsync_ShouldRefuseWithCode_WhenTheyAreTheOnlyAdministratorWhoCanSignIn()
    {
        var users = new FakeUserRepository();
        var dana = SignedUp("Dana Roy", TestRoles.Administrator.Id);
        users.Add(dana);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => EnsureAsync(dana, users));

        Assert.Equal(LastAdministrator.Code, conflict.Code);
        Assert.Equal(
            "Dana Roy is the only administrator who can sign in, so they can't be deactivated. Give someone else the Administrator role and sign-in access first.",
            conflict.Message);
    }

    [Fact]
    public async Task EnsureOthersRemainAsync_ShouldRefuse_WhenOtherAdministratorsCannotSignIn()
    {
        var users = new FakeUserRepository();
        var dana = SignedUp("Dana Roy", TestRoles.Administrator.Id);
        var pending = new User("Pat Lee", TestRoles.Administrator.Id, "pat@sarcio.example", null, null);
        pending.GiveAccess(Now);
        var gone = SignedUp("Old Timer", TestRoles.Administrator.Id);
        gone.Deactivate(Now);
        users.Add(dana);
        users.Add(pending);
        users.Add(gone);

        await Assert.ThrowsAsync<ConflictException>(() => EnsureAsync(dana, users));
    }

    [Fact]
    public async Task EnsureOthersRemainAsync_ShouldAllow_WhenAnotherAdministratorCanSignIn()
    {
        var users = new FakeUserRepository();
        var dana = SignedUp("Dana Roy", TestRoles.Administrator.Id);
        users.Add(dana);
        users.Add(SignedUp("Pat Lee", TestRoles.Administrator.Id));

        await EnsureAsync(dana, users);
    }

    [Fact]
    public async Task EnsureOthersRemainAsync_ShouldAllow_WhenUserIsNotAnAdministrator()
    {
        var users = new FakeUserRepository();
        var julie = SignedUp("Julie Gagnon", TestRoles.Technician.Id);
        users.Add(julie);

        await EnsureAsync(julie, users);
    }

    [Fact]
    public async Task EnsureOthersRemainAsync_ShouldAllow_WhenTheAdministratorCannotSignInAnyway()
    {
        var users = new FakeUserRepository();
        var dana = new User("Dana Roy", TestRoles.Administrator.Id, "dana@sarcio.example", null, null);
        users.Add(dana);

        await EnsureAsync(dana, users);
    }
}
