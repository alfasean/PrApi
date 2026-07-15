using StronglyTypedIds;
using System;


[assembly: StronglyTypedIdDefaults(Template.Long, "long-efcore")]

namespace TaskApi.Domain.Entities.Common;

public interface IId<T>
{
}

[StronglyTypedId(Template.String, "string-efcore")]
public partial struct UserId : IId<string>
{
    public static implicit operator UserId(string id)
    {
        return new UserId(id);
    }
}

[StronglyTypedId(Template.String, "string-efcore")]
public partial struct RoleId : IId<string>
{
    public static implicit operator RoleId(string id)
    {
        return new RoleId(id);
    }
}

[StronglyTypedId(Template.String, "string-efcore")]
public partial struct DepartmentId : IId<string>
{
    public static implicit operator DepartmentId(string id)
    {
        return new DepartmentId(id);
    }
}

[StronglyTypedId(Template.Guid, "guid-efcore")]
public partial struct ProductId : IId<Guid>
{
    public static implicit operator ProductId(Guid id)
    {
        return new ProductId(id);
    }
}

[StronglyTypedId(Template.Guid, "guid-efcore")]
public partial struct StockId : IId<Guid>
{
    public static implicit operator StockId(Guid id)
    {
        return new StockId(id);
    }
}
