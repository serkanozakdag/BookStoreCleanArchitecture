namespace BookStore.Application.Common.Interfaces
{
    public interface IloggerService
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(Exception ex,string message);
        void LogDebug(string message);
    }
}
