namespace ECommerce.OrderService.Services;

public interface IMessageProducer
{
    void SendMessage<T>(string queue, T message);
}