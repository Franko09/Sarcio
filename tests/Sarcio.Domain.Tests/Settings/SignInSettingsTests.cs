using Sarcio.Domain.Common;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Tests.Roles;

namespace Sarcio.Domain.Tests.Settings;

public sealed class SignInSettingsTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static async Task<SignInSettings> RequiringAsync(MfaRequirement requirement, params Guid[] roleIds)
    {
        var settings = new SignInSettings();
        await settings.UpdateMfaAsync(new FakeRoleRepository(), requirement, roleIds, Token);
        return settings;
    }

    [Fact]
    public void Constructor_ShouldRequireMfaOfNobody_WhenNew()
    {
        var settings = new SignInSettings();

        Assert.Equal(SignInSettings.SingletonId, settings.Id);
        Assert.Equal(MfaRequirement.Nobody, settings.MfaRequirement);
        Assert.False(settings.RequiresMfa(TestRoles.Administrator.Id));
    }

    [Fact]
    public async Task RequiresMfa_ShouldBeTrueForEveryRole_WhenEveryoneMustUseIt()
    {
        var settings = await RequiringAsync(MfaRequirement.Everyone);

        Assert.True(settings.RequiresMfa(TestRoles.Operator.Id));
        Assert.True(settings.RequiresMfa(Guid.NewGuid()));
    }

    [Fact]
    public async Task RequiresMfa_ShouldBeTrueOnlyForChosenRoles_WhenRolesAreChosen()
    {
        var settings = await RequiringAsync(MfaRequirement.ChosenRoles, TestRoles.Administrator.Id, TestRoles.Supervisor.Id);

        Assert.True(settings.RequiresMfa(TestRoles.Administrator.Id));
        Assert.True(settings.RequiresMfa(TestRoles.Supervisor.Id));
        Assert.False(settings.RequiresMfa(TestRoles.Operator.Id));
    }

    [Fact]
    public async Task UpdateMfaAsync_ShouldForgetRolesAndCountRepeatsOnce_WhenChosen()
    {
        var chosen = await RequiringAsync(MfaRequirement.ChosenRoles, TestRoles.Supervisor.Id, TestRoles.Supervisor.Id);
        Assert.Equal([TestRoles.Supervisor.Id], chosen.MfaRoleIds);

        var everyone = await RequiringAsync(MfaRequirement.Everyone, TestRoles.Supervisor.Id);
        Assert.Empty(everyone.MfaRoleIds);
    }

    [Fact]
    public async Task UpdateMfaAsync_ShouldRefuseAndKeepValues_WhenChosenRolesAreEmptyOrUnknown()
    {
        var settings = await RequiringAsync(MfaRequirement.Everyone);

        var empty = await Assert.ThrowsAsync<DomainValidationException>(
            () => settings.UpdateMfaAsync(new FakeRoleRepository(), MfaRequirement.ChosenRoles, [], Token));
        var unknown = await Assert.ThrowsAsync<DomainValidationException>(
            () => settings.UpdateMfaAsync(new FakeRoleRepository(), MfaRequirement.ChosenRoles, [Guid.NewGuid()], Token));

        Assert.Equal(["Choose at least one role."], empty.Errors["mfaRoleIds"]);
        Assert.Equal(["There is no such role. Choose roles in the list."], unknown.Errors["mfaRoleIds"]);
        Assert.Equal(MfaRequirement.Everyone, settings.MfaRequirement);
    }

    [Fact]
    public async Task UpdateMfaAsync_ShouldRefuse_WhenRequirementIsMissingOrUnknown()
    {
        var settings = new SignInSettings();

        var missing = await Assert.ThrowsAsync<DomainValidationException>(
            () => settings.UpdateMfaAsync(new FakeRoleRepository(), null, [], Token));
        var unknown = await Assert.ThrowsAsync<DomainValidationException>(
            () => settings.UpdateMfaAsync(new FakeRoleRepository(), (MfaRequirement)42, [], Token));

        Assert.Equal(["Choose who must use MFA."], missing.Errors["mfaRequirement"]);
        Assert.Equal(["Choose who must use MFA."], unknown.Errors["mfaRequirement"]);
    }

    [Fact]
    public async Task ForgetRole_ShouldDropTheRole_WhenOthersRemainChosen()
    {
        var settings = await RequiringAsync(MfaRequirement.ChosenRoles, TestRoles.Supervisor.Id, TestRoles.Technician.Id);

        settings.ForgetRole(TestRoles.Technician.Id);

        Assert.Equal(MfaRequirement.ChosenRoles, settings.MfaRequirement);
        Assert.Equal([TestRoles.Supervisor.Id], settings.MfaRoleIds);
    }

    [Fact]
    public async Task ForgetRole_ShouldRequireNobody_WhenItWasTheLastChosenRole()
    {
        var settings = await RequiringAsync(MfaRequirement.ChosenRoles, TestRoles.Technician.Id);

        settings.ForgetRole(TestRoles.Technician.Id);

        Assert.Equal(MfaRequirement.Nobody, settings.MfaRequirement);
        Assert.Empty(settings.MfaRoleIds);
    }

    [Fact]
    public async Task ForgetRole_ShouldChangeNothing_WhenTheRoleWasNotChosen()
    {
        var settings = await RequiringAsync(MfaRequirement.Everyone);

        settings.ForgetRole(TestRoles.Technician.Id);

        Assert.Equal(MfaRequirement.Everyone, settings.MfaRequirement);
    }
}
