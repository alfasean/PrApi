using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using System.Security.Claims;
using System.Threading.Tasks;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Auth;

public class Session : ISession
{
    private readonly IContext _context;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly Task _initializationTask;

    public Session(IContext context, IHttpContextAccessor contextAccessor)
    {
        _context = context;
        _contextAccessor = contextAccessor;
        _initializationTask = InitializeAsync();
    }

    public User User { get; private set; } = null!;
    public bool IsAuthenticated { get; private set; }

    public async Task WaitForMyInitAsync()
    {
#pragma warning disable VSTHRD003
        await _initializationTask;
#pragma warning restore VSTHRD003
    }

    private async Task InitializeAsync()
    {
        var userId = _contextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId)) return;

        var id = new UserId(userId);
        var user = await _context.Users
            .Include(x => x.Department)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (user is null) return;

        IsAuthenticated = true;
        User = user;
    }
}
