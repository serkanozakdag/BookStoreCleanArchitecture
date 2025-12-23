using MediatR;

namespace BookStore.Application.Features.Authentication.Commands.Login
{
    public record LoginCommand : AuthCommand, IRequest<string>
    {
    }
}
