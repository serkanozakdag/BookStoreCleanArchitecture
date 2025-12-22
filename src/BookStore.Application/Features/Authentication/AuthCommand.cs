namespace BookStore.Application.Features.Authentication.Commands
{
    public abstract record AuthCommand
    {
        public string? UserName { get; init; }
        public string? Password { get; init; }
    }
}
