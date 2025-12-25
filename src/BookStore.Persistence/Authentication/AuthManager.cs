using System.Security.Claims;
using AutoMapper;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
using BookStore.Persistence.Models;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Persistence.Authentication
{
    public class AuthManager : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        private readonly IloggerService _logger;

        private User? _user;

        public AuthManager(UserManager<User> userManager, IMapper mapper, IloggerService logger)
        {
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IdentityResult> RegisterUserAsync(RegisterDto registerDto)
        {
            var user = _mapper.Map<User>(registerDto);
            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
                await _userManager.AddToRolesAsync(user, registerDto.Roles);

            return result;
        }

        public async Task<bool> ValidateUserAsync(LoginDto loginDto)
        {
            _user = await _userManager.FindByNameAsync(loginDto.UserName);
            var result = (_user != null && await _userManager.CheckPasswordAsync(_user, loginDto.Password));
            if (!result)
            {
                _logger.LogWarning($"{nameof(ValidateUserAsync)} : Authentication failed. Wrong username or password.");
            }
            return result;
        }

        public async Task<List<Claim>> GetClaimsAsync()
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, _user.UserName)
            };

            var roles = await _userManager
                .GetRolesAsync(_user);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            return claims;
        }

        public async Task CreateRefreshTokenAsync(string refreshToken)
        {
            _user.RefreshToken = refreshToken;
            _user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            await _userManager.UpdateAsync(_user);

        }

        public async Task<bool> ValidateRefreshTokenAsync(TokenDto tokenDto, string identityName)
        {
            var user = await _userManager.FindByNameAsync(identityName);

            if (user is null || user.RefreshToken != tokenDto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                return false;
            _user = user;

            return true;
        }
    }
}
