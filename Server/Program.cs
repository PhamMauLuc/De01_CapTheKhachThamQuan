using System.Text;
using System.Text.Json;
using Grpc.Core;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using RabbitMQ.Client;
using VisitorPasses;

const string QueueName = "visitor.passes";

var builder = WebApplication.CreateBuilder(args);

// gRPC không dùng TLS trong bài thực hành, vì vậy endpoint dùng HTTP/2 rõ.
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5001, listenOptions =>
        listenOptions.Protocols = HttpProtocols.Http2);
});

builder.Services.AddGrpc();
var app = builder.Build();

app.MapGrpcService<VisitorPassGrpcService>();
app.MapGet("/", () => "Visitor Pass gRPC Server is running.");

app.Run();

public sealed class VisitorPassGrpcService : VisitorPassService.VisitorPassServiceBase
{
    private const string QueueName = "visitor.passes";

    public override async Task<IssueVisitorPassesReply> IssueVisitorPasses(
        IssueVisitorPassesRequest request,
        ServerCallContext context)
    {
        // Câu 4: kiểm tra dữ liệu trước khi gửi thông điệp.
        if (string.IsNullOrWhiteSpace(request.GroupName))
            throw new RpcException(new Status(StatusCode.InvalidArgument,
                "Tên đoàn không được để trống hoặc chỉ chứa khoảng trắng."));

        if (request.PeopleCount < 1)
            throw new RpcException(new Status(StatusCode.InvalidArgument,
                "Số người phải lớn hơn hoặc bằng 1."));

        // Câu 5: tạo một mã phiếu duy nhất, dùng chung cho JSON và phản hồi.
        var ticketId = $"VP-{Guid.NewGuid():N}".ToUpperInvariant();
        var ticket = new VisitorPassTicket(
            ticketId, request.GroupName, request.PeopleCount);
        var json = JsonSerializer.Serialize(ticket);
        var body = Encoding.UTF8.GetBytes(json);

        // Câu 6: gửi qua default exchange, routing key chính là tên queue.
        var factory = new ConnectionFactory { HostName = "localhost" };
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: QueueName,
            mandatory: true,
            basicProperties: properties,
            body: body);

        // Chỉ phản hồi thành công sau khi thao tác publish hoàn tất.
        return new IssueVisitorPassesReply { TicketId = ticketId };
    }
}

public sealed record VisitorPassTicket(
    string TicketId,
    string GroupName,
    int PeopleCount);
