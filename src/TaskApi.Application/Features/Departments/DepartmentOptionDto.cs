using TaskApi.Domain.Entities.Common;


namespace TaskApi.Application.Features.Departments;

public class DepartmentOptionDto 
{
    public DepartmentId Id { get; set; }
    public required string Name { get; set; }
}
