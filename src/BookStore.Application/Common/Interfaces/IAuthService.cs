using System.Security.Claims;
using BookStore.Application.DataTransferObjects;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDto registerDto);
        Task<bool> ValidateUserAsync(LoginDto loginDto);
        Task<bool> ValidateRefreshTokenAsync(TokenDto tokenDto, string identityName);
        Task<List<Claim>> GetClaimsAsync();
        Task CreateRefreshTokenAsync(string refreshToken);
    }
}
