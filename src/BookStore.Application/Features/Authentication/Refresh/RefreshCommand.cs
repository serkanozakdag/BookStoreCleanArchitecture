using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Authentication.Commands.Refresh
{
    public record RefreshCommand : IRequest<TokenDto>
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}
