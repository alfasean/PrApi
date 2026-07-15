using TaskApi.Domain.Entities;
using System.Threading.Tasks;

namespace TaskApi.Domain.Auth.Interfaces;

public interface ISession
{
    public User User { get; }
    public bool IsAuthenticated { get; }
    public Task WaitForMyInitAsync();
}