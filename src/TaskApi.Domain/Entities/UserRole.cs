using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class UserRole
{
    public UserId UserId { get; set; }
    public RoleId RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public User User { get; set; } = null!;
}