using Sarcio.Api.Accounts;
using Sarcio.Api.Assets;
using Sarcio.Api.Roles;
using Sarcio.Api.Settings;
using Sarcio.Api.Users;
using Sarcio.Api.WorkRequests;

namespace Sarcio.Api.Endpoints;

/// <summary>Every endpoint of the API, by aggregate. A new endpoint is added to its group here.</summary>
public static class EndpointMapping
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        // The signed-in user's own account; sign-in and setup are open to everyone, the rest needs a session.
        var account = app.MapGroup("/api/account");
        Map<GetCurrentUser>(account);
        Map<SignIn>(account);
        Map<SignInWithCode>(account);
        Map<SignOut>(account);
        Map<CheckSetupLink>(account);
        Map<SetUpAccount>(account);
        Map<GetMfa>(account);
        Map<StartMfaSetup>(account);
        Map<ConfirmMfaSetup>(account);
        Map<CreateRecoveryCodes>(account);
        Map<TurnOffMfa>(account);

        var requests = app.MapGroup("/api/requests");
        Map<GetWorkRequests>(requests);
        Map<GetWorkRequest>(requests);
        Map<CreateWorkRequest>(requests);
        Map<UpdateWorkRequest>(requests);
        Map<AssignWorkRequest>(requests);
        Map<CancelWorkRequest>(requests);

        var assets = app.MapGroup("/api/equipment");
        Map<GetAssets>(assets);
        Map<GetAsset>(assets);
        Map<CreateAsset>(assets);
        Map<UpdateAsset>(assets);
        Map<RetireAsset>(assets);
        Map<ReactivateAsset>(assets);
        Map<DeleteAsset>(assets);

        var users = app.MapGroup("/api/users");
        Map<GetUsers>(users);
        Map<GetUser>(users);
        Map<CreateUser>(users);
        Map<UpdateUser>(users);
        Map<DeactivateUser>(users);
        Map<ReactivateUser>(users);
        Map<DeleteUser>(users);
        Map<GiveUserAccess>(users);
        Map<RemoveUserAccess>(users);
        Map<ResetUserMfa>(users);

        var roles = app.MapGroup("/api/roles");
        Map<GetRoles>(roles);
        Map<GetPermissions>(roles);
        Map<GetRole>(roles);
        Map<CreateRole>(roles);
        Map<UpdateRole>(roles);
        Map<DeleteRole>(roles);

        var settings = app.MapGroup("/api/settings");
        Map<GetSignInSettings>(settings);
        Map<UpdateSignInSettings>(settings);

        return app;
    }

    private static void Map<TEndpoint>(IEndpointRouteBuilder group)
        where TEndpoint : IEndpoint =>
        TEndpoint.Map(group);
}
