using Ardalis.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Common.Behaviors;

public class AuthPipelineBehavior<TRequest, TResponse>(
    ILogger<AuthPipelineBehavior<TRequest, TResponse>> logger,
    ISession session)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest :
    IAuthorizedRequest<TResponse>
    where TResponse :
    class

{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        const string prefix = nameof(AuthPipelineBehavior<TRequest, TResponse>);

        logger.LogInformation(
            "[{Prefix}] Handle Authorization for request '{RequestData}'",
            prefix,
            typeof(TRequest).Name);
        await session.WaitForMyInitAsync();
        if (session.User is null) return (TResponse)(dynamic)Result.Unauthorized();
        return await next().ConfigureAwait(true);
    }
}