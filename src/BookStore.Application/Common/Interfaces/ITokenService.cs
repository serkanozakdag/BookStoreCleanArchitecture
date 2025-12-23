namespace BookStore.Application.Common.Interfaces
{
    public interface ITokenService
    {
        public Task<string> CraeteTokenAsync();
    }
}
