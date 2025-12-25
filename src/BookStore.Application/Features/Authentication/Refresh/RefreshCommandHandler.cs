using AutoMapper;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using MediatR;

namespace BookStore.Application.Features.Authentication.Commands.Refresh
{
    public record RefreshCommandHandler : IRequestHandler<RefreshCommand, TokenDto>
    {
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public RefreshCommandHandler(IAuthService authService, ITokenService tokenService, IMapper mapper)
        {
            _authService = authService;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<TokenDto> Handle(RefreshCommand request, CancellationToken cancellationToken)
        {
            var tokenDto = _mapper.Map<TokenDto>(request);
            var identityName = _tokenService.GetIdentityName(request.AccessToken);
            var result = await _authService.ValidateRefreshTokenAsync(tokenDto, identityName);

            if (!result)
            {
                throw new RefreshTokenBadRequestException();
            }
            return await _tokenService.CraeteTokenAsync(); //ValidateRefreshTokenAsync metodu AuthService'deki global _user field'ını set eder;

        }
    }
}
