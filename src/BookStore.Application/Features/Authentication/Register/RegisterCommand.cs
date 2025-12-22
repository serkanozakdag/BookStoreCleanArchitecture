using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Application.Features.Authentication.Commands.Register
{
    public record RegisterCommand : AuthCommand, IRequest<IdentityResult>
    {

        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? Email { get; init; }
        public string? PhoneNumber { get; init; }

        public ICollection<string>? Roles { get; init; }
    }
}
