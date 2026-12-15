using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using ClassService.Repositories;
using Models;

namespace ClassService.Messaging;

public class RabbitMqConsumer : BackgroundService
{
    private readonly RabbitMqConnection _rabbitMqConnection;
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMqConsumer(
        RabbitMqConnection rabbitMqConnection,
        IServiceScopeFactory scopeFactory)
    {
        _rabbitMqConnection = rabbitMqConnection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await using var connection =
            await _rabbitMqConnection.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: "fitlife",
            type: ExchangeType.Direct,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: "class.user.delete",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        await channel.QueueBindAsync(
            queue: "class.user.delete",
            exchange: "fitlife",
            routingKey: "user/delete");

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                Console.WriteLine($"Received message: {message}");

                var userDeletedEvent =
                    JsonSerializer.Deserialize<UserDeletedEvent>(message);

                if (userDeletedEvent == null)
                {
                    await channel.BasicNackAsync(
                        deliveryTag: ea.DeliveryTag,
                        multiple: false,
                        requeue: false);

                    return;
                }

                using var scope = _scopeFactory.CreateScope();

                var classBookingRepository = scope.ServiceProvider
                    .GetRequiredService<IClassBookingRepository>();

                var userId = userDeletedEvent.UserId;

                var classBookings =
                    await classBookingRepository.GetAll();

                var userClassBookings = classBookings
                    .Where(cb => cb.MemberId == userId)
                    .ToList();

                var classRepository = scope.ServiceProvider
                    .GetRequiredService<IClassRepository>();

                foreach (var booking in userClassBookings)
                {
                    await classBookingRepository.Delete(booking.Id);

                    if (booking.Status == ClassBooking.BookingStatus.Booked)
                    {
                        await classRepository.RemoveParticipant(booking.ClassId);
                    }
                }

                await channel.BasicAckAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Invalid JSON: {ex.Message}");

                await channel.BasicNackAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing message: {ex.Message}");

                await channel.BasicNackAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "class.user.delete",
            autoAck: false,
            consumer: consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}