using BookStore.Application.DataTransferObjects;

namespace BookStore.Application.Common.Interfaces
{
    public interface ITokenService
    {
        string GetIdentityName(string accessToken);
        Task<TokenDto> CraeteTokenAsync();

    }
}
