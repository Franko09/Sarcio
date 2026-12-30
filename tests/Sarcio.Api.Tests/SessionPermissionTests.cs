using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;

namespace Sarcio.Api.Tests;

/// <summary>Permissions follow the role on every request, and the last administrator can't lock everyone out.</summary>
public sealed class SessionPermissionTests(ApiFactory api)
{
    [Fact]
    public async Task Request_ShouldBeRefused_WhenTheRoleLosesThePermissionDuringTheSession()
    {
        var client = await api.SignInAsync(Permission.ViewEquipment);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/equipment", TestContext.Current.CancellationToken)).StatusCode);

        var account = await client.GetFromJsonAsync<JsonElement>("/api/account", TestContext.Current.CancellationToken);
        await using (var scope = api.Services.CreateAsyncScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var roles = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
            var user = await users.FindByIdAsync(account.GetProperty("id").GetGuid(), TestContext.Current.CancellationToken);
            var current = await roles.FindByIdAsync(user!.RoleId, TestContext.Current.CancellationToken);
            var role = await roles.FindForUpdateAsync(current!.Id, current.Version, TestContext.Current.CancellationToken);
            await role!.UpdateDetailsAsync(roles, role.Name, null, [Permission.ViewUsers], TestContext.Current.CancellationToken);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/equipment", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/users", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task DeactivateUser_ShouldAnswer409_WhenTheyAreTheLastAdministratorWhoCanSignIn()
    {
        var administrator = await api.SignInAsAdministratorAsync();
        var (client, userId) = (administrator.Client, administrator.Id);
        var me = await client.GetFromJsonAsync<JsonElement>($"/api/users/{userId}", TestContext.Current.CancellationToken);

        var response = await client.PostAsJsonAsync(
            $"/api/users/{userId}/deactivate", new { version = me.GetProperty("version").GetString() }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal(LastAdministrator.Code, problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task UpdateWorkRequest_ShouldAnswer403_WhenAnEditorWithoutAssignChangesTheTechnician()
    {
        var client = await api.SignInAsync(Permission.ViewRequests, Permission.EditRequests);
        var requests = await client.GetFromJsonAsync<JsonElement>("/api/requests", TestContext.Current.CancellationToken);
        var request = requests.EnumerateArray().First(r => r.GetProperty("isEditable").GetBoolean());
        var number = request.GetProperty("number").GetString();
        object Edit(Guid? technicianId) => new
        {
            title = request.GetProperty("title").GetString(),
            assetTag = request.GetProperty("asset").GetProperty("assetTag").GetString(),
            description = request.GetProperty("description").GetString(),
            priority = request.GetProperty("priority").GetString(),
            reportedById = request.GetProperty("reportedBy").GetProperty("id").GetGuid(),
            technicianId,
            version = request.GetProperty("version").GetString(),
        };
        var kept = request.TryGetProperty("assignedTo", out var assignee) && assignee.ValueKind == JsonValueKind.Object
            ? assignee.GetProperty("id").GetGuid()
            : (Guid?)null;

        var changed = await client.PutAsJsonAsync($"/api/requests/{number}", Edit(Guid.NewGuid()), TestContext.Current.CancellationToken);
        var unchanged = await client.PutAsJsonAsync($"/api/requests/{number}", Edit(kept), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, changed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unchanged.StatusCode);
    }
}
