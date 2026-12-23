using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

const string QueueName = "visitor.passes";

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("======================================");
Console.WriteLine("       VISITOR PASSES WORKER");
Console.WriteLine("======================================");

var factory = new ConnectionFactory { HostName = "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// Tự khai báo queue để Worker có thể chạy trước Server.
await channel.QueueDeclareAsync(
    queue: QueueName,
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null);

// Câu 10: manual acknowledgement.
var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (_, eventArgs) =>
{
    try
    {
        var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
        var ticket = JsonSerializer.Deserialize<VisitorPassTicket>(json);

        if (ticket is null ||
            string.IsNullOrWhiteSpace(ticket.TicketId) ||
            string.IsNullOrWhiteSpace(ticket.GroupName) ||
            ticket.PeopleCount < 1)
        {
            throw new JsonException("Phiếu thiếu dữ liệu hoặc dữ liệu không hợp lệ.");
        }

        // Câu 8: hiển thị mã phiếu và đủ hai trường nghiệp vụ.
        Console.WriteLine(
            $"[ĐÃ XỬ LÝ] Mã phiếu: {ticket.TicketId} | " +
            $"Tên đoàn: {ticket.GroupName} | Số người: {ticket.PeopleCount}");

        // Chỉ ack sau khi xử lý/ghi console thành công.
        await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"[JSON LỖI] {ex.Message}. Từ chối phiếu, không đưa lại queue.");
        await channel.BasicNackAsync(
            eventArgs.DeliveryTag, multiple: false, requeue: false);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[LỖI XỬ LÝ] {ex.Message}. Worker sẽ đưa phiếu lại queue.");
        await channel.BasicNackAsync(
            eventArgs.DeliveryTag, multiple: false, requeue: true);
    }
};

await channel.BasicConsumeAsync(
    queue: QueueName,
    autoAck: false,
    consumer: consumer);

Console.WriteLine($"Đang lắng nghe hàng đợi: {QueueName}");
Console.WriteLine("Nhấn Ctrl + C để dừng Worker.");

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    await Task.Delay(Timeout.Infinite, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Worker đã dừng.");
}

public sealed record VisitorPassTicket(
    string TicketId,
    string GroupName,
    int PeopleCount);
