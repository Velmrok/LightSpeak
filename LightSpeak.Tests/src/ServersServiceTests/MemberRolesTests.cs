using LightSpeak.AppHost.src.Constants;
using Microsoft.EntityFrameworkCore;
using ServersService.src;
using ServersService.src.dto;
using ServersService.src.models;
using ServersService.src.permissions;

namespace LightSpeak.Tests.src.ServersServiceTests;

public class MemberRolesTests : TestBase
{
    private Task<AppDbContext> CreateDbContext(CancellationToken ct)
        => Fixture.CreateDbContextAsync<AppDbContext>(ResourcesNames.ServersDatabase, ct);

    private static string RoleUrl(string serverId, string userId, string roleId)
        => $"api/servers/{serverId}/members/{userId}/roles/{roleId}";

    private async Task<(HttpClient Client, TestUser Owner, string ServerId)> CreateOwnerWithServerAsync(CancellationToken ct)
    {
        var client = CreateClient();
        var owner = await LoginOnFreshTestUserAsync(client, ct);
        var serverId = (await CreateServerAsync(client, "Test Server", ct)).ServerId;
        return (client, owner, serverId);
    }

    private static async Task<Role> GetRoleAsync(AppDbContext db, string serverId, string name, CancellationToken ct)
        => await db.Roles.FirstAsync(r => r.ServerId == serverId && r.Name == name, ct);

    private static Role AddRole(AppDbContext db, string serverId, string name, int priority, Permission permissions = Permission.ReadOnChannel)
    {
        var role = new Role { ServerId = serverId, Name = name, Priority = priority, Permissions = permissions, Color = "#000000" };
        db.Roles.Add(role);
        return role;
    }

    private static string AddMember(AppDbContext db, string serverId, params Role[] roles)
    {
        var userId = Guid.NewGuid().ToString();
        db.UserSnapshots.Add(new UserSnapshot { Id = userId, Name = $"member_{userId[..8]}", AvatarUrl = "" });
        db.Members.Add(new Member { UserId = userId, ServerId = serverId, Roles = [.. roles] });
        return userId;
    }

    private static async Task<List<string>> MemberRoleNamesAsync(AppDbContext db, string serverId, string userId, CancellationToken ct)
        => await db.Members
            .Where(m => m.ServerId == serverId && m.UserId == userId)
            .SelectMany(m => m.Roles)
            .Select(r => r.Name)
            .ToListAsync(ct);

    [Fact]
    public async Task AssignRole_Returns204_AndAddsRoleToMember()
    {
        var ct = CancellationToken.None;
        var (client, _, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 2;
            roleId = AddRole(db, serverId, "Moderator", 1).Id;
            targetId = AddMember(db, serverId, everyone);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var check = await CreateDbContext(ct);
        Assert.Contains("Moderator", await MemberRoleNamesAsync(check, serverId, targetId, ct));
    }

    [Fact]
    public async Task AssignRole_Returns204_AndDoesNotDuplicate_WhenMemberAlreadyHasRole()
    {
        var ct = CancellationToken.None;
        var (client, _, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 2;
            var moderator = AddRole(db, serverId, "Moderator", 1);
            roleId = moderator.Id;
            targetId = AddMember(db, serverId, everyone, moderator);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var check = await CreateDbContext(ct);
        Assert.Single(await MemberRoleNamesAsync(check, serverId, targetId, ct), "Moderator");
    }

    [Fact]
    public async Task RemoveRole_Returns204_AndRemovesRoleFromMember()
    {
        var ct = CancellationToken.None;
        var (client, _, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 2;
            var moderator = AddRole(db, serverId, "Moderator", 1);
            roleId = moderator.Id;
            targetId = AddMember(db, serverId, everyone, moderator);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.DeleteAsync(RoleUrl(serverId, targetId, roleId), ct);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var check = await CreateDbContext(ct);
        var roles = await MemberRoleNamesAsync(check, serverId, targetId, ct);
        Assert.DoesNotContain("Moderator", roles);
        Assert.Contains(DefaultRoles.EveryoneRoleName, roles);
    }

    [Fact]
    public async Task RemoveRole_Returns204_WhenMemberDoesNotHaveRole()
    {
        var ct = CancellationToken.None;
        var (client, _, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 2;
            roleId = AddRole(db, serverId, "Moderator", 1).Id;
            targetId = AddMember(db, serverId, everyone);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.DeleteAsync(RoleUrl(serverId, targetId, roleId), ct);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [InlineData(DefaultRoles.EveryoneRoleName)]
    [InlineData(DefaultRoles.OwnerRoleName)]
    public async Task AssignRole_Returns422_ForProtectedRoles(string roleName)
    {
        var ct = CancellationToken.None;
        var (client, _, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            roleId = (await GetRoleAsync(db, serverId, roleName, ct)).Id;
            targetId = AddMember(db, serverId, everyone);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_Returns403_WhenRoleIsNotBelowActorsTopRole()
    {
        var ct = CancellationToken.None;
        var (client, owner, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 3;
            var helper = AddRole(db, serverId, "Helper", 2, Permission.ManageRoles);
            roleId = AddRole(db, serverId, "Moderator", 1).Id;
            var actor = await db.Members.Include(m => m.Roles).FirstAsync(m => m.ServerId == serverId && m.UserId == owner.Id, ct);
            actor.Roles.RemoveAll(r => r.Name == DefaultRoles.OwnerRoleName);
            actor.Roles.Add(helper);
            targetId = AddMember(db, serverId, everyone);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        await using var check = await CreateDbContext(ct);
        Assert.DoesNotContain("Moderator", await MemberRoleNamesAsync(check, serverId, targetId, ct));
    }

    [Fact]
    public async Task AssignRole_Returns403_WhenTargetRanksAboveActor()
    {
        var ct = CancellationToken.None;
        var (client, owner, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 4;
            var moderator = AddRole(db, serverId, "Moderator", 1);
            var helper = AddRole(db, serverId, "Helper", 2, Permission.ManageRoles);
            roleId = AddRole(db, serverId, "Junior", 3).Id;
            var actor = await db.Members.Include(m => m.Roles).FirstAsync(m => m.ServerId == serverId && m.UserId == owner.Id, ct);
            actor.Roles.RemoveAll(r => r.Name == DefaultRoles.OwnerRoleName);
            actor.Roles.Add(helper);
            targetId = AddMember(db, serverId, everyone, moderator);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_Returns204_WhenActorRanksAboveRoleAndTarget()
    {
        var ct = CancellationToken.None;
        var (client, owner, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 3;
            var helper = AddRole(db, serverId, "Helper", 1, Permission.ManageRoles);
            roleId = AddRole(db, serverId, "Junior", 2).Id;
            var actor = await db.Members.Include(m => m.Roles).FirstAsync(m => m.ServerId == serverId && m.UserId == owner.Id, ct);
            actor.Roles.RemoveAll(r => r.Name == DefaultRoles.OwnerRoleName);
            actor.Roles.Add(helper);
            targetId = AddMember(db, serverId, everyone);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var check = await CreateDbContext(ct);
        Assert.Contains("Junior", await MemberRoleNamesAsync(check, serverId, targetId, ct));
    }

    [Fact]
    public async Task AssignRole_Returns403_WhenActorLacksManageRoles()
    {
        var ct = CancellationToken.None;
        var (client, owner, serverId) = await CreateOwnerWithServerAsync(ct);
        string targetId, roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 2;
            roleId = AddRole(db, serverId, "Moderator", 1).Id;
            var actor = await db.Members.Include(m => m.Roles).FirstAsync(m => m.ServerId == serverId && m.UserId == owner.Id, ct);
            actor.Roles.RemoveAll(r => r.Name == DefaultRoles.OwnerRoleName);
            targetId = AddMember(db, serverId, everyone);
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, targetId, roleId), null, ct);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AssignRole_Returns404_WhenTargetIsNotMember()
    {
        var ct = CancellationToken.None;
        var (client, _, serverId) = await CreateOwnerWithServerAsync(ct);
        string roleId;
        await using (var db = await CreateDbContext(ct))
        {
            var everyone = await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct);
            everyone.Priority = 2;
            roleId = AddRole(db, serverId, "Moderator", 1).Id;
            await db.SaveChangesAsync(ct);
        }

        var response = await client.PutAsync(RoleUrl(serverId, Guid.NewGuid().ToString(), roleId), null, ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetServerDetails_ReturnsRoleIds_ForEachMember()
    {
        var ct = CancellationToken.None;
        var (client, owner, serverId) = await CreateOwnerWithServerAsync(ct);
        string ownerRoleId, everyoneRoleId;
        await using (var db = await CreateDbContext(ct))
        {
            ownerRoleId = (await GetRoleAsync(db, serverId, DefaultRoles.OwnerRoleName, ct)).Id;
            everyoneRoleId = (await GetRoleAsync(db, serverId, DefaultRoles.EveryoneRoleName, ct)).Id;
        }

        var response = await client.GetAsync($"api/servers/{serverId}", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await ReadFromJson<GetServerDetailsResponse>(response, ct)).Data;
        Assert.NotNull(data);
        var me = data.Members.Single(m => m.Id == owner.Id);
        Assert.NotNull(me.RoleIds);
        Assert.Equivalent(new[] { ownerRoleId, everyoneRoleId }, me.RoleIds);
    }
}
