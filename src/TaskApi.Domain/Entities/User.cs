using TaskApi.Domain.Entities.Common;
using System.Collections.Generic;

namespace TaskApi.Domain.Entities;

public class User : Entity<UserId>
{
    public override UserId Id { get; set; }
    public required DepartmentId DepartmentId { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }

    public List<UserRole> UserRoles { get; set; } = [];
    public Department Department { get; set; } = null!;
}