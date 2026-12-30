using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Tests.Common;
using static Sarcio.Domain.Roles.Permission;

namespace Sarcio.Domain.Tests.Roles;

public sealed class RoleTests
{
    private static Task<Role> CreateAsync(
        FakeRoleRepository roles, string? name = "Team lead", string? description = null, IEnumerable<Permission>? permissions = null) =>
        Role.CreateAsync(roles, name, description, permissions ?? [ViewRequests, AssignRequests], TestContext.Current.CancellationToken);

    [Fact]
    public void Constructor_ShouldTrimTextAndCountEachPermissionOnce_WhenValuesAreValid()
    {
        var role = new Role(" Team lead ", "  ", [AssignRequests, ViewRequests, AssignRequests]);

        Assert.Equal("Team lead", role.Name);
        Assert.Null(role.Description);
        Assert.Equal([ViewRequests, AssignRequests], role.Permissions.Order());
        Assert.False(role.IsAdministrator);
    }

    [Fact]
    public void Constructor_ShouldRefuseEveryBrokenRule_WhenValuesAreInvalid() =>
        ValidationAssert.Fails(
            () => new Role(" ", new string('d', Role.DescriptionMaxLength + 1), [(Permission)99]),
            ("name", "Name is required."),
            ("description", $"Description can't be longer than {Role.DescriptionMaxLength} characters."),
            ("permissions", "Choose permissions from the list."));

    [Fact]
    public void Constructor_ShouldAcceptTextAtTheLimits_WhenExactlyAtThem()
    {
        var role = new Role(new string('n', Role.NameMaxLength), new string('d', Role.DescriptionMaxLength), []);

        Assert.Equal(Role.NameMaxLength, role.Name.Length);
        Assert.Empty(role.Permissions);
    }

    [Fact]
    public void CreateAdministrator_ShouldHaveEveryPermission_WhenCreated()
    {
        var role = Role.CreateAdministrator(Guid.NewGuid(), "Administrator", null);

        Assert.True(role.IsAdministrator);
        Assert.Equal(Enum.GetValues<Permission>().Order(), role.Permissions.Order());
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateRole_WhenNameIsFree()
    {
        var role = await CreateAsync(new FakeRoleRepository(), description: " Leads a shift ");

        Assert.Equal("Team lead", role.Name);
        Assert.Equal("Leads a shift", role.Description);
        Assert.True(role.Allows(AssignRequests));
        Assert.False(role.Allows(TakeRepairs));
    }

    [Theory]
    [InlineData("Technician")]
    [InlineData(" technician ")]
    public Task CreateAsync_ShouldRefuseName_WhenAnotherRoleHasIt(string name) =>
        ValidationAssert.FailsAsync(
            () => CreateAsync(new FakeRoleRepository(), name: name),
            ("name", $"There is already a role named {name.Trim()}."));

    [Fact]
    public async Task UpdateDetailsAsync_ShouldChangeNameDescriptionAndPermissions_WhenValuesAreValid()
    {
        var roles = new FakeRoleRepository();
        var role = await CreateAsync(roles);

        await role.UpdateDetailsAsync(roles, "Shift lead", "Nights", [TakeRepairs], TestContext.Current.CancellationToken);

        Assert.Equal("Shift lead", role.Name);
        Assert.Equal("Nights", role.Description);
        Assert.Equal([TakeRepairs], role.Permissions);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldAllowItsOwnNameInAnotherCase_WhenRenamed()
    {
        var roles = new FakeRoleRepository();
        var role = await CreateAsync(roles);
        roles.Add(role);

        await role.UpdateDetailsAsync(roles, "TEAM LEAD", null, [], TestContext.Current.CancellationToken);

        Assert.Equal("TEAM LEAD", role.Name);
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldChangeNothing_WhenNameIsTakenByAnotherRole()
    {
        var roles = new FakeRoleRepository();
        var role = await CreateAsync(roles);

        await ValidationAssert.FailsAsync(
            () => role.UpdateDetailsAsync(roles, "Operator", "New", [TakeRepairs], TestContext.Current.CancellationToken),
            ("name", "There is already a role named Operator."));

        Assert.Equal("Team lead", role.Name);
        Assert.Null(role.Description);
        Assert.Equal([ViewRequests, AssignRequests], role.Permissions.Order());
    }

    [Fact]
    public async Task UpdateDetailsAsync_ShouldKeepEveryPermission_WhenRoleIsAdministrator()
    {
        var roles = new FakeRoleRepository();
        var administrator = Role.CreateAdministrator(Guid.NewGuid(), "Admin", null);

        await administrator.UpdateDetailsAsync(roles, "Owner", "Runs the place", [ViewRequests], TestContext.Current.CancellationToken);

        Assert.Equal("Owner", administrator.Name);
        Assert.Equal(Enum.GetValues<Permission>().Order(), administrator.Permissions.Order());
    }

    [Fact]
    public void IsWithin_ShouldBeTrue_WhenEveryPermissionIsHeld()
    {
        var role = new Role("Team lead", null, [ViewRequests, AssignRequests]);

        Assert.True(role.IsWithin(new HashSet<Permission> { ViewRequests, AssignRequests, ManageRoles }));
    }

    [Fact]
    public void IsWithin_ShouldBeFalse_WhenOnePermissionIsNotHeld()
    {
        var role = new Role("Team lead", null, [ViewRequests, ManageAccess]);

        Assert.False(role.IsWithin(new HashSet<Permission> { ViewRequests, ManageRoles }));
    }

    [Fact]
    public void IsWithin_ShouldBeFalse_WhenRoleIsAdministratorAndOneIsMissing()
    {
        var held = Enum.GetValues<Permission>().Where(permission => permission != ManageSignInSettings).ToHashSet();

        Assert.False(TestRoles.Administrator.IsWithin(held));
    }

    [Fact]
    public void EnsureCanBeDeleted_ShouldAllow_WhenNobodyHasRole() =>
        new Role("Team lead", null, []).EnsureCanBeDeleted(0);

    [Theory]
    [InlineData(1, "1 user has the Team lead role. Give them another role first.")]
    [InlineData(4, "4 users have the Team lead role. Give them another role first.")]
    public void EnsureCanBeDeleted_ShouldRefuseWithInUseCode_WhenUsersHaveRole(int userCount, string message)
    {
        var conflict = Assert.Throws<ConflictException>(() => new Role("Team lead", null, []).EnsureCanBeDeleted(userCount));

        Assert.Equal(message, conflict.Message);
        Assert.Equal(ConflictException.InUseCode, conflict.Code);
    }

    [Fact]
    public void EnsureCanBeDeleted_ShouldRefuse_WhenRoleIsAdministrator()
    {
        var conflict = Assert.Throws<ConflictException>(() => TestRoles.Administrator.EnsureCanBeDeleted(0));

        Assert.Equal("Administrator is the built-in administrator role: someone must always be able to manage access.", conflict.Message);
    }
}
