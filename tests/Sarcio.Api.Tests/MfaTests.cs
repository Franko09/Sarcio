using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Sarcio.Domain.Roles;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Tests;

/// <summary>
/// Multi-factor authentication end to end: setup, the code step after the password, recovery codes,
/// remembered devices, the lockout, and MFA required by the sign-in settings. The tests that change the
/// settings are all here, so they never run at the same time.
/// </summary>
public sealed class MfaTests(ApiFactory api)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(Token);

    /// <summary>Turns MFA on for the signed-in user, returning the key and the recovery codes.</summary>
    private static async Task<(string Key, string[] RecoveryCodes)> TurnOnAsync(HttpClient client)
    {
        var setup = await JsonAsync(await client.PostAsync("/api/account/mfa/setup", null, Token));
        var key = setup.GetProperty("key").GetString()!;
        var confirmed = await client.PostAsJsonAsync("/api/account/mfa/confirm", new { code = Totp.Code(key) }, Token);
        confirmed.EnsureSuccessStatusCode();
        var codes = (await JsonAsync(confirmed)).GetProperty("recoveryCodes").EnumerateArray().Select(code => code.GetString()!).ToArray();
        return (key, codes);
    }

    private static Task<HttpResponseMessage> PasswordAsync(HttpClient client, string email) =>
        client.PostAsJsonAsync("/api/account/sign-in", new { email, password = ApiFactory.Password, keepSignedIn = false }, Token);

    private static Task<HttpResponseMessage> CodeAsync(HttpClient client, string code, bool rememberDevice = false) =>
        client.PostAsJsonAsync("/api/account/sign-in/code", new { code, rememberDevice }, Token);

    private async Task SetRequirementAsync(string requirement, params Guid[] roleIds)
    {
        var administrator = (await api.SignInAsAdministratorAsync()).Client;
        var current = await administrator.GetFromJsonAsync<JsonElement>("/api/settings/sign-in", Token);
        var response = await administrator.PutAsJsonAsync(
            "/api/settings/sign-in",
            new { mfaRequirement = requirement, mfaRoleIds = roleIds, version = current.GetProperty("version").GetString() },
            Token);
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task ConfirmMfaSetup_ShouldTurnOnWithTenRecoveryCodes_WhenTheCodeMatches()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        var setup = await JsonAsync(await user.Client.PostAsync("/api/account/mfa/setup", null, Token));
        var key = setup.GetProperty("key").GetString()!;

        var wrong = await user.Client.PostAsJsonAsync("/api/account/mfa/confirm", new { code = "000000" }, Token);
        var right = await user.Client.PostAsJsonAsync("/api/account/mfa/confirm", new { code = Totp.Code(key) }, Token);
        var status = await user.Client.GetFromJsonAsync<JsonElement>("/api/account/mfa", Token);
        var again = await user.Client.PostAsync("/api/account/mfa/setup", null, Token);

        Assert.StartsWith("otpauth://totp/Sarcio%3A", setup.GetProperty("authenticatorUri").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(MfaRules.RecoveryCodeCount, (await JsonAsync(right)).GetProperty("recoveryCodes").GetArrayLength());
        Assert.True(status.GetProperty("isOn").GetBoolean());
        Assert.Equal(MfaRules.RecoveryCodeCount, status.GetProperty("recoveryCodesLeft").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task SignIn_ShouldAskForACode_WhenMfaIsOn()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        var (key, _) = await TurnOnAsync(user.Client);
        var client = api.CreateClient();

        var password = await JsonAsync(await PasswordAsync(client, user.Email));
        var beforeCode = await client.GetAsync("/api/requests", Token);
        var wrong = await CodeAsync(client, "000000");
        var right = await CodeAsync(client, Totp.Code(key));

        Assert.True(password.GetProperty("codeNeeded").GetBoolean());
        Assert.Equal(HttpStatusCode.Unauthorized, beforeCode.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, right.StatusCode);
        Assert.Equal(user.Id, (await JsonAsync(right)).GetProperty("user").GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/requests", Token)).StatusCode);
    }

    [Fact]
    public async Task SignInWithCode_ShouldAcceptARecoveryCodeOnce_WhenTheAppIsMissing()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        var (_, codes) = await TurnOnAsync(user.Client);

        var first = api.CreateClient();
        await PasswordAsync(first, user.Email);
        var used = await CodeAsync(first, $" {codes[0].ToLowerInvariant()} ");
        var second = api.CreateClient();
        await PasswordAsync(second, user.Email);
        var reused = await CodeAsync(second, codes[0]);
        var status = await first.GetFromJsonAsync<JsonElement>("/api/account/mfa", Token);

        Assert.Equal(HttpStatusCode.OK, used.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, reused.StatusCode);
        Assert.Equal(MfaRules.RecoveryCodeCount - 1, status.GetProperty("recoveryCodesLeft").GetInt32());
    }

    [Fact]
    public async Task SignIn_ShouldSkipTheCode_WhenTheDeviceWasRememberedUntilMfaIsReset()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        var (key, _) = await TurnOnAsync(user.Client);
        var client = api.CreateClient();
        await PasswordAsync(client, user.Email);
        await CodeAsync(client, Totp.Code(key), rememberDevice: true);
        await client.PostAsync("/api/account/sign-out", null, Token);

        var remembered = await JsonAsync(await PasswordAsync(client, user.Email));
        var administrator = (await api.SignInAsAdministratorAsync()).Client;
        (await administrator.PostAsync($"/api/users/{user.Id}/reset-mfa", null, Token)).EnsureSuccessStatusCode();
        await client.PostAsync("/api/account/sign-out", null, Token);
        var afterReset = await JsonAsync(await PasswordAsync(client, user.Email));
        var (newKey, _) = await TurnOnAsync(client);
        await client.PostAsync("/api/account/sign-out", null, Token);
        var withNewKey = await JsonAsync(await PasswordAsync(client, user.Email));

        Assert.False(remembered.GetProperty("codeNeeded").GetBoolean());
        Assert.False(afterReset.GetProperty("codeNeeded").GetBoolean());
        Assert.NotEqual(key, newKey);
        Assert.True(withNewKey.GetProperty("codeNeeded").GetBoolean());
    }

    [Fact]
    public async Task SignInWithCode_ShouldLockOut_WhenWrongCodesReachTheLimit()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        var (key, _) = await TurnOnAsync(user.Client);
        var client = api.CreateClient();
        await PasswordAsync(client, user.Email);

        for (var i = 0; i < SignInRules.MaxFailedTries; i++)
        {
            await CodeAsync(client, "000000");
        }

        var right = await CodeAsync(client, Totp.Code(key));
        var problem = await JsonAsync(right);

        Assert.Equal(HttpStatusCode.BadRequest, right.StatusCode);
        Assert.Equal(MfaRules.WrongCodeMessage, problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task SignInWithCode_ShouldAskForThePasswordAgain_WhenNoPasswordCameFirst()
    {
        var response = await CodeAsync(api.CreateClient(), "123456");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("code-step-expired", (await JsonAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Session_ShouldAllowOnlyMfaSetup_WhenTheRoleRequiresItUntilItIsOn()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        await SetRequirementAsync("ChosenRoles", user.RoleId);
        try
        {
            var account = await user.Client.GetFromJsonAsync<JsonElement>("/api/account", Token);
            var refused = await user.Client.GetAsync("/api/requests", Token);
            await TurnOnAsync(user.Client);
            var allowed = await user.Client.GetAsync("/api/requests", Token);
            var turnOff = await user.Client.PostAsync("/api/account/mfa/turn-off", null, Token);

            Assert.True(account.GetProperty("mfaSetupRequired").GetBoolean());
            Assert.Empty(account.GetProperty("permissions").EnumerateArray());
            Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
            Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, turnOff.StatusCode);
            Assert.Equal("mfa-required", (await JsonAsync(turnOff)).GetProperty("code").GetString());
        }
        finally
        {
            await SetRequirementAsync("Nobody");
        }
    }

    [Fact]
    public async Task TurnOffMfa_ShouldTurnItOff_WhenNotRequired()
    {
        var user = await api.SignUpAsync(Permission.ViewRequests);
        await TurnOnAsync(user.Client);

        var response = await user.Client.PostAsync("/api/account/mfa/turn-off", null, Token);
        var client = api.CreateClient();
        var password = await JsonAsync(await PasswordAsync(client, user.Email));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False((await JsonAsync(response)).GetProperty("isOn").GetBoolean());
        Assert.False(password.GetProperty("codeNeeded").GetBoolean());
    }
}
