namespace OrderApi.Messaging.Interfaces
{
    public interface IMessagePublisher
    {
        void Publish(string message);
    }
}