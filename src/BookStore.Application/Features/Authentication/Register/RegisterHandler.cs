using AutoMapper;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Application.Features.Authentication.Commands.Register
{
    public record RegisterHandler : IRequestHandler<RegisterCommand, IdentityResult>
    {

        private readonly IMapper _mapper;
        private readonly IAuthService _authService;

        public RegisterHandler(IMapper mapper, IAuthService authService)
        {
            _mapper = mapper;
            _authService = authService;
        }

        public async Task<IdentityResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            return await _authService
                .RegisterUserAsync(_mapper.Map<RegisterDto>(request));

        }
    }
}
