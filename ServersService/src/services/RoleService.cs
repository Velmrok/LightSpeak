using Common.Constants;
using Common.Dto;
using Common.Errors;
using Microsoft.EntityFrameworkCore;
using ServersService.src.dto;
using ServersService.src.models;
using ServersService.src.permissions;

namespace ServersService.src.services;

public class RoleService(AppDbContext db) : IRoleService
{
    private const string section = ResourcesSectionNames.Servers;
    private async Task<CallResult<(Server Server, Member Member)>> GetServerAndMemberAsync(string serverId, string userId, CancellationToken ct)
    {
        var member = await db.Members
            .Include(m => m.Server)
            .Include(m => m.Roles)
            .FirstOrDefaultAsync(m => m.UserId == userId && m.ServerId == serverId, ct);

        if (member is null || member.Server is null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Server.NotFound", $"Server with ID '{serverId}' not found.");
            return CallResult.Fail(section, error);
        }
           

        return CallResult.Success(section, (member.Server, member));
    }

    public async Task<CallResult<CreateRoleResponse>> CreateRoleAsync(string serverId, string userId, CreateRoleRequest request, CancellationToken ct)
    {
        var serverAndMemberResult = await GetServerAndMemberAsync(serverId, userId, ct);
        if (!serverAndMemberResult.IsSuccess) return serverAndMemberResult.AsFailure();
        var (server, member) = serverAndMemberResult.Data;

        var perms = PermissionCalculator.CalculatePermissions(member);
        if (!perms.HasFlag(Permission.ManageRoles))
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Create.Forbidden", $"User with ID '{userId}' does not have permission to create roles.");
            return CallResult.Fail(section, error);
        }
        var memberRole = member.Roles.GetMostPowerfulRole();
        if (memberRole == null || memberRole.Priority >= request.Priority)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Create.Forbidden", $"User with ID '{userId}' does not have permission to create a role with priority '{request.Priority}'.");
            return CallResult.Fail(section, error);
        }
        var newRolePerms = request.Permissions.ToMask();
        if ((newRolePerms & ~perms) != Permission.None)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Create.Forbidden", $"User with ID '{userId}' does not have permission to assign the requested permissions.");
            return CallResult.Fail(section, error);
        }
        var serverRoles = await db.Roles.Where(r => r.ServerId == serverId).ToListAsync(ct);
        if (serverRoles.Any(r => r.Name == request.Name))
        {
            var error = new AppError(DomainErrorCode.Conflict, "Role.Create.DuplicateName", $"A role with the name '{request.Name}' already exists in the server.");
            return CallResult.Fail(section, error);
        }
         if(request.Name == DefaultRoles.EveryoneRoleName || request.Name == DefaultRoles.OwnerRoleName)
        {
            var error = new AppError(DomainErrorCode.BusinessRule, "Role.Edit.Forbidden", $"Cannot create role named '{request.Name}'.");
            return CallResult.Fail(section, error);
        }
       
        if (serverRoles.Any(r => r.Priority == request.Priority))
        {
            serverRoles.ForEach(r => { if (r.Priority >= request.Priority) r.Priority++; });
        }

        var everyone = serverRoles.First(r => r.Name == DefaultRoles.EveryoneRoleName);
        var lowestOther = serverRoles
            .Where(r => r != everyone)
            .Select(r => r.Priority)
            .Append(request.Priority)
            .Max();
        everyone.Priority = Math.Max(everyone.Priority, lowestOther + 1);

        var newRole = new Role
        {
            Name = request.Name,
            Priority = request.Priority,
            Permissions = newRolePerms,
            ServerId = serverId,
            Color = request.Color
        };
        db.Roles.Add(newRole);
        await db.SaveChangesAsync(ct);
        var response = new CreateRoleResponse(newRole.Id, newRole.Name, newRole.Priority, newRole.Color, newRole.Permissions.ToList());
        return CallResult.Success(section, response);
    }

    public async Task<CallResult<GetRolesResponse>> GetRolesAsync(string serverId, string userId, CancellationToken ct)
    {
        var serverAndMemberResult = await GetServerAndMemberAsync(serverId, userId, ct);
        if (!serverAndMemberResult.IsSuccess) return serverAndMemberResult.AsFailure();

        var roles = await db.Roles
            .Where(r => r.ServerId == serverId)
            .OrderBy(r => r.Priority)
            .ToListAsync(ct);
        var response = new GetRolesResponse([.. roles.Select(r => new RoleDto(r.Id, r.Name, r.Priority, r.Color, r.Permissions.ToList()))]);
        return CallResult.Success(section, response);
    }

    public async Task<CallResult<PatchRoleResponse>> PatchRoleAsync(string serverId, string userId, PatchRoleRequest request, CancellationToken ct)
    {
        var serverAndMemberResult = await GetServerAndMemberAsync(serverId, userId, ct);
        if (!serverAndMemberResult.IsSuccess) return serverAndMemberResult.AsFailure();
        var (server, member) = serverAndMemberResult.Data;

        var perms = PermissionCalculator.CalculatePermissions(member);
        if (!perms.HasFlag(Permission.ManageRoles))
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Create.Forbidden", $"User with ID '{userId}' does not have permission to create roles.");
            return CallResult.Fail(section, error);
        }

        var roleToEdit = await db.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId && r.ServerId == serverId, cancellationToken: ct);
        if (roleToEdit == null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Role.NotFound", $"Role with ID '{request.RoleId}' not found.");
            return CallResult.Fail(section, error);
        }
        var memberRole = member.Roles.GetMostPowerfulRole();
        if (memberRole == null || memberRole.Priority >= roleToEdit.Priority)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Edit.Forbidden", $"User with ID '{userId}' does not have permission to edit this role.");
            return CallResult.Fail(section, error);
        }
        if((roleToEdit.Name == DefaultRoles.EveryoneRoleName || roleToEdit.Name == DefaultRoles.OwnerRoleName  ) &&request.NewName != null)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Edit.Forbidden", $"Name of the role '{roleToEdit.Name}' cannot be changed.");
            return CallResult.Fail(section, error);
        }
        if(request.NewName == DefaultRoles.EveryoneRoleName || request.NewName == DefaultRoles.OwnerRoleName)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Edit.Forbidden", $"Cannot change role name to '{request.NewName}'.");
            return CallResult.Fail(section, error);
        }
       
        roleToEdit.Name = request.NewName ?? roleToEdit.Name;

        var add = request.AddedPermissions?.ToMask() ?? Permission.None;
        var remove = request.RemovedPermissions?.ToMask() ?? Permission.None;
        

         var newRolePerms = (roleToEdit.Permissions | add) & ~remove;
        if ((newRolePerms & ~perms) != Permission.None)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Create.Forbidden", $"User with ID '{userId}' does not have permission to assign the requested permissions.");
            return CallResult.Fail(section, error);
        }

        roleToEdit.Permissions |= add;
        roleToEdit.Permissions &= ~remove;
        roleToEdit.Color = request.NewColor ?? roleToEdit.Color;

        await db.SaveChangesAsync(ct);
        var response = new PatchRoleResponse(roleToEdit.Id, roleToEdit.Name, roleToEdit.Color, roleToEdit.Permissions.ToList());
        return CallResult.Success(section, response);
    }

    public async Task<CallResult> DeleteRoleAsync(string serverId, string userId, string roleId, CancellationToken ct)
    {
        var serverAndMemberResult = await GetServerAndMemberAsync(serverId, userId, ct);
        if (!serverAndMemberResult.IsSuccess) return serverAndMemberResult.AsFailure();
        var (server, member) = serverAndMemberResult.Data;

        var roleToDelete = await db.Roles.FirstOrDefaultAsync(r => r.Id == roleId && r.ServerId == serverId, cancellationToken: ct);
        if (roleToDelete == null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Role.NotFound", $"Role with ID '{roleId}' not found.");
            return CallResult.Fail(section, error);
        }

        var memberRole = member.Roles.GetMostPowerfulRole();
        if (memberRole == null || memberRole.Priority >= roleToDelete.Priority || roleToDelete.Name == DefaultRoles.EveryoneRoleName || roleToDelete.Name == DefaultRoles.OwnerRoleName)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Delete.Forbidden", $"User with ID '{userId}' does not have permission to delete this role.");
            return CallResult.Fail(section, error);
        }

        db.Roles.Remove(roleToDelete);
        await db.SaveChangesAsync(ct);
        return CallResult.Success(section);
    }
    private async Task<CallResult<(Member Target, Role Role)>> PrepareRoleChangeAsync(
    string serverId, string userId, string targetUserId, string roleId, CancellationToken ct)
    {
        var actor = await db.Members
            .Include(m => m.Roles)
            .FirstOrDefaultAsync(m => m.ServerId == serverId && m.UserId == userId, ct);
        var target = await db.Members
            .Include(m => m.Roles)
            .FirstOrDefaultAsync(m => m.ServerId == serverId && m.UserId == targetUserId, ct);
        var role = await db.Roles
            .FirstOrDefaultAsync(r => r.Id == roleId && r.ServerId == serverId, ct);

        if (actor is null || target is null || role is null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Role.Member.NotFound", "Server, member or role not found.");
            return CallResult.Fail(section, error);
        }

        if (role.Name is DefaultRoles.EveryoneRoleName or DefaultRoles.OwnerRoleName)
        {
            var error = new AppError(DomainErrorCode.BusinessRule, "Role.Member.Protected", $"Role '{role.Name}' cannot be assigned or removed manually.");
            return CallResult.Fail(section, error);
        }

        var actorTop = actor.Roles.Min(r => r.Priority);
        var targetTop = target.Roles.Count > 0 ? target.Roles.Min(r => r.Priority) : int.MaxValue;
        if (actorTop >= role.Priority || (userId != targetUserId && actorTop >= targetTop))
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Role.Member.Forbidden", "You cannot manage this role or this member.");
            return CallResult.Fail(section, error);
        }

        return CallResult.Success(section, (target, role));
    }

    public async Task<CallResult> AssignRoleAsync(string serverId, string userId, string targetUserId, string roleId, CancellationToken ct)
    {
        var prepared = await PrepareRoleChangeAsync(serverId, userId, targetUserId, roleId, ct);
        if (!prepared.IsSuccess) return prepared.AsFailure();
        var (target, role) = prepared.Data;

        if (target.Roles.All(r => r.Id != role.Id))
        {
            target.Roles.Add(role);
            await db.SaveChangesAsync(ct);
        }
        return CallResult.Success(section);
    }

    public async Task<CallResult> RemoveRoleAsync(string serverId, string userId, string targetUserId, string roleId, CancellationToken ct)
    {
        var prepared = await PrepareRoleChangeAsync(serverId, userId, targetUserId, roleId, ct);
        if (!prepared.IsSuccess) return prepared.AsFailure();
        var (target, role) = prepared.Data;

        var existing = target.Roles.FirstOrDefault(r => r.Id == role.Id);
        if (existing is not null)
        {
            target.Roles.Remove(existing);
            await db.SaveChangesAsync(ct);
        }
        return CallResult.Success(section);
    }
        public async Task<CallResult<List<string>>> UpdateRoleOrderAsync(string serverId, string userId, List<string> roleIds, CancellationToken ct)
    {
        var server = await db.Servers
            .Include(s => s.Roles)
            .FirstOrDefaultAsync(s => s.Id == serverId, ct);
        var member = await db.Members.Include(m => m.Roles).FirstOrDefaultAsync(m => m.ServerId == serverId && m.UserId == userId, ct);
        if (server == null || member == null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "ServerNotFound", $"Server with ID '{serverId}' not found.");
            return CallResult.Fail(section, error);
        }
        var actorTop = member.Roles.GetMostPowerfulRole()?.Priority ?? int.MaxValue;
        var currentOrder = server.Roles.OrderBy(r => r.Priority).Select(r => r.Id).ToList();
        var lockedCount = server.Roles.Count(r => r.Priority <= actorTop);
        if (!roleIds.Take(lockedCount).SequenceEqual(currentOrder.Take(lockedCount)))
        {
            var error = new AppError(DomainErrorCode.Forbidden, "InsufficientPermissions", "You do not have permission to reorder roles above your own.");
            return CallResult.Fail(section, error);
        }
        if (server.Roles.Count != roleIds.Count)
        {
            var error = new AppError(DomainErrorCode.Validation, "RoleCountMismatch", "The number of role IDs provided does not match the number of roles in the server.");
            return CallResult.Fail(section, error);
        }



        var rolesToUpdate = server.Roles.Where(r => roleIds.Contains(r.Id)).ToList();

        if (rolesToUpdate.Count != roleIds.Count)
        {
            var error = new AppError(DomainErrorCode.Validation, "InvalidRoleIds", "One or more role IDs are invalid");
            return CallResult.Fail(section, error);
        }
        var everyoneRoleId = server.Roles.First(r => r.Name == DefaultRoles.EveryoneRoleName).Id;
        var ownerRoleId = server.Roles.First(r => r.Name == DefaultRoles.OwnerRoleName).Id;
        if(roleIds[0]!= ownerRoleId || roleIds[^1]!= everyoneRoleId)
        {
            var error = new AppError(DomainErrorCode.Validation, "InvalidRoleOrder", "The first role must be the owner role and the last role must be the everyone role.");
            return CallResult.Fail(section, error);
        }
        if(roleIds.Distinct().Count() != roleIds.Count)
        {
            var error = new AppError(DomainErrorCode.Validation, "DuplicateRoleIds", "Duplicate role IDs are not allowed in the order.");
            return CallResult.Fail(section, error);
        }

        for (int i = 1; i < roleIds.Count - 1; i++)
        {
            
            var role = rolesToUpdate.First(r => r.Id == roleIds[i]);
            role.Priority = i;
        }

        await db.SaveChangesAsync(ct);

        return CallResult.Success(section, roleIds);
    }
}