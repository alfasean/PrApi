using TaskApi.Application.Auth;
using MediatR;

namespace TaskApi.Application.Common;

public interface IAuthorizedRequest<out TResponse> : IRequest<TResponse>;