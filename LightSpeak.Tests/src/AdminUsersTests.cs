using System.Net.Http.Json;
using LightSpeak.AppHost.src.Constants;
using Microsoft.EntityFrameworkCore;
using ProfileService.src.admin;
using ServersService.src.models;
using ProfileDbContext = ProfileService.src.database.AppDbContext;
using ServersDbContext = ServersService.src.AppDbContext;

namespace LightSpeak.Tests.src;

public class AdminUsersTests : TestBase
{
    private static readonly TimeSpan PropagationTimeout = TimeSpan.FromSeconds(30);

    private Task<ProfileDbContext> ProfileDb(CancellationToken ct)
        => Fixture.CreateDbContextAsync<ProfileDbContext>(ResourcesNames.ProfileDatabase, ct);

    private Task<ServersDbContext> ServersDb(CancellationToken ct)
        => Fixture.CreateDbContextAsync<ServersDbContext>(ResourcesNames.ServersDatabase, ct);

    private static CreateUserRequest NewUserRequest(List<string>? roles = null)
    {
        var username = $"created_{Guid.NewGuid():N}";
        return new CreateUserRequest(username, $"{username}@example.com", "Password123!", roles);
    }

    [Fact]
    public async Task NonAdmin_CannotManageUsers()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        var user = await LoginOnFreshTestUserAsync(client, ct);
        var other = await CreateUniqueTestUserAsync(ct);

        var create = await client.PostAsJsonAsync("/api/admin/users", NewUserRequest(), ct);
        var update = await client.PatchAsJsonAsync($"/api/admin/users/{other.Id}", new UpdateUserRequest("hacked", null, null, null, null), ct);
        var delete = await client.DeleteAsync($"/api/admin/users/{other.Id}", ct);
        var list = await client.GetAsync("/api/admin/users", ct);
        var details = await client.GetAsync($"/api/admin/users/{other.Id}", ct);

        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, details.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task Admin_CreatesUser_AndProfileIsCreated()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);
        var request = NewUserRequest();

        var json = await client.PostAsJsonAsync("/api/admin/users", request, ct);

        Assert.Equal(HttpStatusCode.Created, json.StatusCode);
        var created = (await ReadFromJson<CreateUserResponse>(json, ct)).Data;
        Assert.NotNull(created);
        await Eventually.Assert(async () =>
        {
            await using var db = await ProfileDb(ct);
            var profile = await db.Profiles.AsNoTracking().FirstOrDefaultAsync(p => p.Id == created.Id, ct);
            Assert.NotNull(profile);
            Assert.Equal(request.Username, profile.Username);
            Assert.Equal(request.Email, profile.Email);
        }, PropagationTimeout, ct);
    }

    [Fact]
    public async Task Admin_CreatesUserWithAdminRole_AndThatUserCanUseAdminEndpoints()
    {
        var ct = CancellationToken.None;
        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);
        var request = NewUserRequest(["admin"]);

        var json = await adminClient.PostAsJsonAsync("/api/admin/users", request, ct);
        Assert.Equal(HttpStatusCode.Created, json.StatusCode);

        var newAdminClient = Fixture.CreateGatewayClient(new CookieContainer());
        await _authClient.LoginAsync(newAdminClient, request.Username, request.Password, ct);
        var create = await newAdminClient.PostAsJsonAsync("/api/admin/users", NewUserRequest(), ct);

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
    }

    [Fact]
    public async Task Admin_CreateUser_ReturnsBadRequest_ForUnknownRole()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);

        var json = await client.PostAsJsonAsync("/api/admin/users", NewUserRequest(["superuser"]), ct);

        Assert.Equal(HttpStatusCode.BadRequest, json.StatusCode);
    }

    [Fact]
    public async Task Admin_CreateUser_ReturnsConflict_WhenUsernameIsTaken()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);
        var existing = await CreateUniqueTestUserAsync(ct);

        var json = await client.PostAsJsonAsync("/api/admin/users",
            new CreateUserRequest(existing.Username, $"other_{Guid.NewGuid():N}@example.com", "Password123!", null), ct);

        Assert.Equal(HttpStatusCode.Conflict, json.StatusCode);
    }

    [Fact]
    public async Task Admin_UpdatesUsername_AndProfileAndServerSnapshotFollow()
    {
        var ct = CancellationToken.None;
        var userClient = Fixture.CreateGatewayClient(new CookieContainer());
        var user = await LoginOnFreshTestUserAsync(userClient, ct);
        await CreateServerAsync(userClient, "Server", ct);

        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);
        var newUsername = $"renamed_{Guid.NewGuid():N}";

        var json = await adminClient.PatchAsJsonAsync($"/api/admin/users/{user.Id}",
            new UpdateUserRequest(newUsername, null, null, null, null), ct);

        Assert.Equal(HttpStatusCode.NoContent, json.StatusCode);
        await Eventually.Assert(async () =>
        {
            await using var profileDb = await ProfileDb(ct);
            var profile = await profileDb.Profiles.AsNoTracking().FirstAsync(p => p.Id == user.Id, ct);
            Assert.Equal(newUsername, profile.Username);

            await using var serversDb = await ServersDb(ct);
            var snapshot = await serversDb.UserSnapshots.AsNoTracking().FirstAsync(u => u.Id == user.Id, ct);
            Assert.Equal(newUsername, snapshot.Name);
        }, PropagationTimeout, ct);
    }

    [Fact]
    public async Task Admin_UpdatesPassword_AndUserCanLoginWithIt()
    {
        var ct = CancellationToken.None;
        var user = await CreateUniqueTestUserAsync(ct);
        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);

        var json = await adminClient.PatchAsJsonAsync($"/api/admin/users/{user.Id}",
            new UpdateUserRequest(null, null, "NewPassword123!", null, null), ct);

        Assert.Equal(HttpStatusCode.NoContent, json.StatusCode);
        var userClient = Fixture.CreateGatewayClient(new CookieContainer());
        await _authClient.LoginAsync(userClient, user.Username, "NewPassword123!", ct);
    }

    [Fact]
    public async Task Admin_DisablesUser_AndUserCannotLogin()
    {
        var ct = CancellationToken.None;
        var user = await CreateUniqueTestUserAsync(ct);
        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);

        var json = await adminClient.PatchAsJsonAsync($"/api/admin/users/{user.Id}",
            new UpdateUserRequest(null, null, null, false, null), ct);

        Assert.Equal(HttpStatusCode.NoContent, json.StatusCode);
        var userClient = Fixture.CreateGatewayClient(new CookieContainer());
        var login = await userClient.PostAsJsonAsync("/api/login", new { username = user.Username, password = user.Password }, ct);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task Admin_UpdateUser_ReturnsNotFound_ForMissingUser()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);

        var json = await client.PatchAsJsonAsync($"/api/admin/users/{Guid.NewGuid()}",
            new UpdateUserRequest("whatever", null, null, null, null), ct);

        Assert.Equal(HttpStatusCode.NotFound, json.StatusCode);
    }

    [Fact]
    public async Task Admin_CannotRemoveOwnAdminRole_OrDeleteSelf()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        var admin = await LoginOnFreshAdminAsync(client, ct);

        var demote = await client.PatchAsJsonAsync($"/api/admin/users/{admin.Id}",
            new UpdateUserRequest(null, null, null, null, []), ct);
        var delete = await client.DeleteAsync($"/api/admin/users/{admin.Id}", ct);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, demote.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
    }

    [Fact]
    public async Task Admin_DeletesUser_AndProfileIsSoftDeletedAndSnapshotAnonymized()
    {
        var ct = CancellationToken.None;
        var userClient = Fixture.CreateGatewayClient(new CookieContainer());
        var user = await LoginOnFreshTestUserAsync(userClient, ct);
        await CreateServerAsync(userClient, "Server", ct);

        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);

        var json = await adminClient.DeleteAsync($"/api/admin/users/{user.Id}", ct);

        Assert.Equal(HttpStatusCode.NoContent, json.StatusCode);
        await Eventually.Assert(async () =>
        {
            await using var profileDb = await ProfileDb(ct);
            var profile = await profileDb.Profiles.AsNoTracking().FirstAsync(p => p.Id == user.Id, ct);
            Assert.True(profile.IsDeleted);
            Assert.NotNull(profile.DeletedAt);
            Assert.False(await profileDb.UserServerPositions.AnyAsync(p => p.UserId == user.Id, ct));

            await using var serversDb = await ServersDb(ct);
            var snapshot = await serversDb.UserSnapshots.AsNoTracking().FirstAsync(u => u.Id == user.Id, ct);
            Assert.True(snapshot.IsDeleted);
            Assert.Empty(snapshot.Name);
            Assert.False(await serversDb.Members.AnyAsync(m => m.UserId == user.Id, ct));
        }, PropagationTimeout, ct);
    }

    [Fact]
    public async Task Admin_ListUsers_FiltersBySearch_AndPaginates()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);
        var tag = Guid.NewGuid().ToString("N");
        var created = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            var request = new CreateUserRequest($"list_{tag}_{i}", $"list_{tag}_{i}@example.com", "Password123!", null);
            var json = await client.PostAsJsonAsync("/api/admin/users", request, ct);
            Assert.Equal(HttpStatusCode.Created, json.StatusCode);
            created.Add((await ReadFromJson<CreateUserResponse>(json, ct)).Data!.Id);
        }

        await Eventually.Assert(async () =>
        {
            var json = await client.GetAsync($"/api/admin/users?search={tag}&sortBy=username&sortDir=desc&page=1&pageSize=2", ct);
            Assert.Equal(HttpStatusCode.OK, json.StatusCode);
            var page = (await ReadFromJson<PagedResponse<AdminUserListItem>>(json, ct)).Data!;
            Assert.Equal(3, page.Total);
            Assert.Equal([$"list_{tag}_2", $"list_{tag}_1"], page.Items.Select(u => u.Username));
        }, PropagationTimeout, ct);

        var second = await client.GetAsync($"/api/admin/users?search={tag}&sortBy=username&sortDir=desc&page=2&pageSize=2", ct);
        var secondPage = (await ReadFromJson<PagedResponse<AdminUserListItem>>(second, ct)).Data!;
        Assert.Equal([$"list_{tag}_0"], secondPage.Items.Select(u => u.Username));
    }

    [Fact]
    public async Task Admin_ListUsers_FiltersByStatus()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);
        var tag = Guid.NewGuid().ToString("N");
        var activeRequest = new CreateUserRequest($"active_{tag}", $"active_{tag}@example.com", "Password123!", null);
        var deletedRequest = new CreateUserRequest($"deleted_{tag}", $"deleted_{tag}@example.com", "Password123!", null);
        await client.PostAsJsonAsync("/api/admin/users", activeRequest, ct);
        var deletedJson = await client.PostAsJsonAsync("/api/admin/users", deletedRequest, ct);
        var deletedId = (await ReadFromJson<CreateUserResponse>(deletedJson, ct)).Data!.Id;
        await Eventually.Assert(async () =>
        {
            await using var db = await ProfileDb(ct);
            Assert.True(await db.Profiles.AnyAsync(p => p.Id == deletedId, ct));
        }, PropagationTimeout, ct);

        var delete = await client.DeleteAsync($"/api/admin/users/{deletedId}", ct);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        await Eventually.Assert(async () =>
        {
            var deleted = await ListUsernamesAsync(client, $"search={tag}&status=deleted", ct);
            Assert.Equal([deletedRequest.Username], deleted);
        }, PropagationTimeout, ct);
        Assert.Equal([activeRequest.Username], await ListUsernamesAsync(client, $"search={tag}", ct));
        Assert.Equal(2, (await ListUsernamesAsync(client, $"search={tag}&status=all", ct)).Count);
    }

    [Theory]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=101")]
    [InlineData("page=0")]
    [InlineData("status=banned")]
    [InlineData("sortBy=password")]
    [InlineData("sortDir=up")]
    [InlineData("createdFrom=2026-02-01&createdTo=2026-01-01")]
    public async Task Admin_ListUsers_ReturnsBadRequest_ForInvalidQuery(string query)
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);

        var json = await client.GetAsync($"/api/admin/users?{query}", ct);

        Assert.Equal(HttpStatusCode.BadRequest, json.StatusCode);
    }

    [Fact]
    public async Task Admin_GetsUserDetails_WithRolesAndEnabled()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);
        var request = NewUserRequest(["admin"]);
        var created = await client.PostAsJsonAsync("/api/admin/users", request, ct);
        var id = (await ReadFromJson<CreateUserResponse>(created, ct)).Data!.Id;

        await Eventually.Assert(async () =>
        {
            var json = await client.GetAsync($"/api/admin/users/{id}", ct);
            Assert.Equal(HttpStatusCode.OK, json.StatusCode);
            var details = (await ReadFromJson<AdminUserDetails>(json, ct)).Data!;
            Assert.Equal(request.Username, details.Username);
            Assert.Equal(request.Email, details.Email);
            Assert.True(details.Enabled);
            Assert.False(details.IsDeleted);
            Assert.Contains("admin", details.Roles);
        }, PropagationTimeout, ct);
    }

    [Fact]
    public async Task Admin_GetUserDetails_ReturnsDeletedUser_AndNotFoundForMissing()
    {
        var ct = CancellationToken.None;
        var user = await CreateUniqueTestUserAsync(ct);
        var client = CreateClient();
        await LoginOnFreshAdminAsync(client, ct);
        await Eventually.Assert(async () =>
        {
            await using var db = await ProfileDb(ct);
            Assert.True(await db.Profiles.AnyAsync(p => p.Id == user.Id, ct));
        }, PropagationTimeout, ct);

        await client.DeleteAsync($"/api/admin/users/{user.Id}", ct);

        await Eventually.Assert(async () =>
        {
            var json = await client.GetAsync($"/api/admin/users/{user.Id}", ct);
            Assert.Equal(HttpStatusCode.OK, json.StatusCode);
            var details = (await ReadFromJson<AdminUserDetails>(json, ct)).Data!;
            Assert.True(details.IsDeleted);
            Assert.False(details.Enabled);
            Assert.Empty(details.Roles);
        }, PropagationTimeout, ct);
        var missing = await client.GetAsync($"/api/admin/users/{Guid.NewGuid()}", ct);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private async Task<List<string>> ListUsernamesAsync(HttpClient client, string query, CancellationToken ct)
    {
        var json = await client.GetAsync($"/api/admin/users?{query}", ct);
        Assert.Equal(HttpStatusCode.OK, json.StatusCode);
        var page = (await ReadFromJson<PagedResponse<AdminUserListItem>>(json, ct)).Data!;
        return [.. page.Items.Select(u => u.Username)];
    }

    [Fact]
    public async Task DeletingOwner_TransfersOwnership_ToHighestRankedMember()
    {
        var ct = CancellationToken.None;
        var (owner, serverId) = await CreateOwnerWithServerAsync(ct);
        var suffix = Guid.NewGuid().ToString("N");
        string moderatorId, memberId;

        await using (var db = await ServersDb(ct))
        {
            var everyone = await db.Roles.FirstAsync(r => r.ServerId == serverId && r.Name == "Everyone", ct);
            everyone.Priority = 2;
            var moderator = new Role { Name = "Moderator", Permissions = everyone.Permissions, ServerId = serverId, Priority = 1, Color = "#000000" };
            db.Roles.Add(moderator);

            moderatorId = AddMember(db, serverId, $"zzz_{suffix}", everyone, moderator);
            memberId = AddMember(db, serverId, $"aaa_{suffix}", everyone);
            await db.SaveChangesAsync(ct);
        }

        await DeleteAsAdminAsync(owner.Id, ct);

        await AssertEventuallyOwnerAsync(serverId, moderatorId, ct);
        await using var check = await ServersDb(ct);
        Assert.False(await IsOwnerAsync(check, serverId, memberId, ct));
    }

    [Fact]
    public async Task DeletingOwner_TransfersOwnership_Alphabetically_WhenRanksAreEqual()
    {
        var ct = CancellationToken.None;
        var (owner, serverId) = await CreateOwnerWithServerAsync(ct);
        var suffix = Guid.NewGuid().ToString("N");
        string firstId;

        await using (var db = await ServersDb(ct))
        {
            var everyone = await db.Roles.FirstAsync(r => r.ServerId == serverId && r.Name == "Everyone", ct);
            AddMember(db, serverId, $"Bob_{suffix}", everyone);
            firstId = AddMember(db, serverId, $"alice_{suffix}", everyone);
            await db.SaveChangesAsync(ct);
        }

        await DeleteAsAdminAsync(owner.Id, ct);

        await AssertEventuallyOwnerAsync(serverId, firstId, ct);
    }

    [Fact]
    public async Task DeletingOwner_DeletesServer_WhenNoMembersRemain()
    {
        var ct = CancellationToken.None;
        var (owner, serverId) = await CreateOwnerWithServerAsync(ct);

        await DeleteAsAdminAsync(owner.Id, ct);

        await Eventually.Assert(async () =>
        {
            await using var db = await ServersDb(ct);
            Assert.False(await db.Servers.AnyAsync(s => s.Id == serverId, ct));
        }, PropagationTimeout, ct);
    }

    private async Task<(TestUser Owner, string ServerId)> CreateOwnerWithServerAsync(CancellationToken ct)
    {
        var ownerClient = Fixture.CreateGatewayClient(new CookieContainer());
        var owner = await LoginOnFreshTestUserAsync(ownerClient, ct);
        var server = await CreateServerAsync(ownerClient, "Owned server", ct);
        return (owner, server.ServerId);
    }

    private async Task DeleteAsAdminAsync(string userId, CancellationToken ct)
    {
        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);
        var json = await adminClient.DeleteAsync($"/api/admin/users/{userId}", ct);
        Assert.Equal(HttpStatusCode.NoContent, json.StatusCode);
    }

    private static string AddMember(ServersDbContext db, string serverId, string name, params Role[] roles)
    {
        var userId = Guid.NewGuid().ToString();
        db.UserSnapshots.Add(new UserSnapshot { Id = userId, Name = name, AvatarUrl = "" });
        db.Members.Add(new Member { UserId = userId, ServerId = serverId, Roles = [.. roles] });
        return userId;
    }

    private async Task AssertEventuallyOwnerAsync(string serverId, string userId, CancellationToken ct)
    {
        await Eventually.Assert(async () =>
        {
            await using var db = await ServersDb(ct);
            Assert.True(await IsOwnerAsync(db, serverId, userId, ct));
        }, PropagationTimeout, ct);
    }

    private static Task<bool> IsOwnerAsync(ServersDbContext db, string serverId, string userId, CancellationToken ct)
        => db.Members.AnyAsync(m => m.ServerId == serverId && m.UserId == userId && m.Roles.Any(r => r.Name == "Owner"), ct);
}
