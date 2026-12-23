using Grpc.Core;
using Grpc.Net.Client;
using VisitorPasses;

// Câu 3: nhận đúng hai đối số: tên đoàn và số người.
if (args.Length != 2)
{
    Console.WriteLine("Cách chạy:");
    Console.WriteLine("dotnet run --project Client -- \"Ten doan\" 25");
    return;
}

if (!int.TryParse(args[1], out var peopleCount))
{
    Console.WriteLine("Lỗi: đối số thứ hai phải là số nguyên.");
    return;
}

using var channel = GrpcChannel.ForAddress("http://localhost:5001");
var client = new VisitorPassService.VisitorPassServiceClient(channel);

var request = new IssueVisitorPassesRequest
{
    GroupName = args[0],
    PeopleCount = peopleCount
};

try
{
    // Câu 9: deadline 3 giây.
    var reply = await client.IssueVisitorPassesAsync(
        request,
        deadline: DateTime.UtcNow.AddSeconds(3));

    Console.WriteLine($"Tạo phiếu thành công! Mã phiếu: {reply.TicketId}");
}
catch (RpcException ex)
{
    if (ex.StatusCode == StatusCode.DeadlineExceeded)
        Console.WriteLine("Lỗi: yêu cầu quá thời hạn 3 giây.");
    else if (ex.StatusCode == StatusCode.InvalidArgument)
        Console.WriteLine($"Dữ liệu không hợp lệ: {ex.Status.Detail}");
    else
        Console.WriteLine($"Lỗi gRPC ({ex.StatusCode}): {ex.Status.Details.Status=}");
}
