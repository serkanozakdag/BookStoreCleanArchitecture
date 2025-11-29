using BookStore.Application.Common.Interfaces;
using NLog;

namespace BookStore.Infrastructure.Logging
{
    public class LoggerManager : IloggerService
    {
        public static ILogger _logger = LogManager.GetCurrentClassLogger();

        public void LogDebug(string message) => _logger.Debug(message);
        

        public void LogError(Exception ex,string message)=>_logger.Error(ex,message);

        public void LogInfo(string message) =>_logger.Info(message);

        public void LogWarning(string message)=> _logger.Warn(message);
    }
}
