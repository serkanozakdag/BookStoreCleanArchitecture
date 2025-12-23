using AutoMapper;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Authentication.Commands.Login
{
    public record LoginHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        private readonly IAuthService _authService;

        public LoginHandler(IMapper mapper, ITokenService tokenService, IAuthService authService)
        {
            _mapper = mapper;
            _tokenService = tokenService;
            _authService = authService;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var loginDto = _mapper.Map<LoginDto>(request);
            var result = await _authService.ValidateUserAsync(loginDto);
            if (!result)
                return string.Empty;
            return await _tokenService.CraeteTokenAsync();
           
        }
    }
}
