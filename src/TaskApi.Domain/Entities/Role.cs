using TaskApi.Domain.Entities.Common;
using System.Collections.Generic;

namespace TaskApi.Domain.Entities;

public class Role : Entity<RoleId>
{
    public override RoleId Id { get; set; }
    public required string Name { get; set; }

    public List<UserRole> UsersRoles { get; set; } = [];
}