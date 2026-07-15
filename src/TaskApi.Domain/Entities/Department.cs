using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class Department : Entity<DepartmentId>
{
    public override required DepartmentId Id { get; set; }
    public required string Name { get; set; }
    public required string Initial { get; set; }
}