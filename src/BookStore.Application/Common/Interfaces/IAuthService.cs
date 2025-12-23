using System.Security.Claims;
using BookStore.Application.DataTransferObjects;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDto registerDto);
        Task<bool> ValidateUserAsync(LoginDto loginDto);
        Task<List<Claim>> GetClaimsAsync();
    }
}
