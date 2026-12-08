using RabbitMQ.Client;

namespace ClassService.Messaging;

public class RabbitMqConnection
{
    private readonly ConnectionFactory _factory;

    public RabbitMqConnection(IConfiguration configuration)
    {
        _factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"]!,
            Port = configuration.GetValue<int>("RabbitMQ:Port")
        };
    }

    public async Task<IConnection> CreateConnectionAsync()
    {
        return await _factory.CreateConnectionAsync();
    }
}