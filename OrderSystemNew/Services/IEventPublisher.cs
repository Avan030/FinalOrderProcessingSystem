using OrderSystem.Shared.Models;

namespace OrderSystem.Api.Services
{
    public interface IEventPublisher
    {
        Task PublishOrderCreatedAsync(Order order);
    }
}
