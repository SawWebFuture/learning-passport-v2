using shared.Models;

namespace shared.Services
{
    public interface IServiceBusService
    {
        public Task QueueMessage(string Message);
    }
}
