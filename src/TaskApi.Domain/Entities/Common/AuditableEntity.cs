using System;

namespace TaskApi.Domain.Entities.Common;

public abstract class AuditableEntity<T> : Entity<T>
{
    public DateTime CreatedAt { get; set; }
    public UserId? CreatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public UserId? UpdatedById { get; set; }
}
