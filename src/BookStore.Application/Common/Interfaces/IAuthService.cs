using BookStore.Application.DataTransferObjects;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Application.Common.Interfaces.EfCore
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterDto registerDto);
    }
}
