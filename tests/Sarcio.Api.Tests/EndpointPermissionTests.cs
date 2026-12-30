using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Sarcio.Domain.Roles;

namespace Sarcio.Api.Tests;

/// <summary>
/// Every endpoint against the permission it needs: a user holding only that permission gets past
/// authorization (any answer but 401 or 403), and one holding every other permission gets 403.
/// </summary>
public sealed class EndpointPermissionTests(ApiFactory api)
{
    private const string UnknownId = "00000000-0000-0000-0000-0000000000aa";
    private static readonly object Version = new { version = "AAAAAAAAAAA=" };

    /// <summary>Method, path, body (null for none) and the permissions any of which lets the call through.</summary>
    public static TheoryData<string, string, bool, Permission[]> Endpoints() => new()
    {
        { "GET", "/api/requests", false, [Permission.ViewRequests] },
        { "GET", "/api/requests/WR-9999", false, [Permission.ViewRequests] },
        { "POST", "/api/requests", true, [Permission.ReportRequests] },
        { "PUT", "/api/requests/WR-9999", true, [Permission.EditRequests] },
        { "POST", "/api/requests/WR-9999/assign", true, [Permission.AssignRequests] },
        { "POST", "/api/requests/WR-9999/cancel", true, [Permission.CancelRequests] },
        { "GET", "/api/equipment", false, [Permission.ViewEquipment, Permission.ReportRequests, Permission.EditRequests] },
        { "GET", "/api/equipment/NOPE-99", false, [Permission.ViewEquipment] },
        { "POST", "/api/equipment", true, [Permission.ManageEquipment] },
        { "PUT", "/api/equipment/NOPE-99", true, [Permission.ManageEquipment] },
        { "POST", "/api/equipment/NOPE-99/retire", true, [Permission.ManageEquipment] },
        { "POST", "/api/equipment/NOPE-99/reactivate", true, [Permission.ManageEquipment] },
        { "DELETE", "/api/equipment/NOPE-99", true, [Permission.ManageEquipment] },
        { "GET", "/api/users", false, [Permission.ViewUsers, Permission.ReportRequests, Permission.EditRequests, Permission.AssignRequests] },
        { "GET", $"/api/users/{UnknownId}", false, [Permission.ViewUsers] },
        { "POST", "/api/users", true, [Permission.ManageUsers] },
        { "PUT", $"/api/users/{UnknownId}", true, [Permission.ManageUsers] },
        { "POST", $"/api/users/{UnknownId}/deactivate", true, [Permission.ManageUsers] },
        { "POST", $"/api/users/{UnknownId}/reactivate", true, [Permission.ManageUsers] },
        { "DELETE", $"/api/users/{UnknownId}", true, [Permission.ManageUsers] },
        { "POST", $"/api/users/{UnknownId}/give-access", true, [Permission.ManageAccess] },
        { "POST", $"/api/users/{UnknownId}/remove-access", true, [Permission.ManageAccess] },
        { "GET", "/api/roles", false, [Permission.ViewUsers, Permission.ManageRoles] },
        { "GET", "/api/roles/permissions", false, [Permission.ViewUsers, Permission.ManageRoles] },
        { "GET", $"/api/roles/{UnknownId}", false, [Permission.ViewUsers, Permission.ManageRoles] },
        { "POST", "/api/roles", true, [Permission.ManageRoles] },
        { "PUT", $"/api/roles/{UnknownId}", true, [Permission.ManageRoles] },
        { "DELETE", $"/api/roles/{UnknownId}", true, [Permission.ManageRoles] },
        { "POST", $"/api/users/{UnknownId}/reset-mfa", false, [Permission.ManageAccess] },
        { "GET", "/api/settings/sign-in", false, [Permission.ManageSignInSettings] },
        { "PUT", "/api/settings/sign-in", true, [Permission.ManageSignInSettings] },
    };

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string path, bool withBody) =>
        client.SendAsync(new HttpRequestMessage(new HttpMethod(method), path)
        {
            // A version and nothing else: enough to get past the version check, and refused or not found after.
            Content = withBody ? JsonContent.Create(Version) : null,
        }, TestContext.Current.CancellationToken);

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Endpoint_ShouldLetThrough_WhenRoleHasOnlyItsPermission(
        string method, string path, bool withBody, Permission[] anyOf)
    {
        foreach (var permission in anyOf)
        {
            var client = await api.SignInAsync(permission);

            var response = await SendAsync(client, method, path, withBody);

            Assert.True(
                response.StatusCode is not HttpStatusCode.Forbidden and not HttpStatusCode.Unauthorized,
                $"{method} {path} with only {permission} answered {(int)response.StatusCode}.");
        }
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Endpoint_ShouldAnswer403WithPlainMessage_WhenRoleHasEveryOtherPermission(
        string method, string path, bool withBody, Permission[] anyOf)
    {
        var client = await api.SignInAsync([.. Enum.GetValues<Permission>().Except(anyOf)]);

        var response = await SendAsync(client, method, path, withBody);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal("You don't have permission to do this.", problem.GetProperty("detail").GetString());
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Endpoint_ShouldAnswer401_WhenNobodyIsSignedIn(
        string method, string path, bool withBody, Permission[] anyOf)
    {
        _ = anyOf;

        var response = await SendAsync(api.CreateClient(), method, path, withBody);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
