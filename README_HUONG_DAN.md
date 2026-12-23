# HƯỚNG DẪN LÀM BÀI – MÃ ĐỀ 01: CẤP THẺ KHÁCH THAM QUAN

Bài làm có 3 project: Client, Server, Worker và hợp đồng dùng chung `Protos/visitor.proto`.

## 1. Chuẩn bị

- Cài .NET 10 SDK.
- Khởi động RabbitMQ trên máy, địa chỉ mặc định `localhost`.
- Giải nén toàn bộ thư mục này. Không tách riêng các project khỏi thư mục gốc.

Mở PowerShell tại thư mục `De01_CapTheKhachThamQuan` (thư mục có file `Test02Starter.slnx`).

## 2. Khôi phục và biên dịch

Chạy lần lượt:

```powershell
dotnet --version
dotnet restore .\Test02Starter.slnx
dotnet build .\Test02Starter.slnx --no-restore
```

Nếu máy chỉ có .NET 11 SDK, có thể thử build bằng SDK đó; project hiện đặt TargetFramework `net10.0`, nên tốt nhất cài .NET 10 SDK theo yêu cầu gói Starter.

## 3. Chạy chương trình – cần 3 cửa sổ PowerShell

Tất cả cửa sổ đều mở tại thư mục gốc `De01_CapTheKhachThamQuan`.

**Cửa sổ 1 – chạy RabbitMQ:** bảo đảm RabbitMQ đang chạy trên localhost trước khi tiếp tục. Nếu cài RabbitMQ dạng Windows Service, có thể kiểm tra trong Services hoặc chạy `Get-Service *Rabbit*`.

**Cửa sổ 2 – chạy Worker:**

```powershell
dotnet run --project .\Worker\Worker.csproj
```

Bạn sẽ thấy `Đang lắng nghe hàng đợi: visitor.passes`. Worker có thể chạy trước Server vì tự khai báo hàng đợi.

**Cửa sổ 3 – chạy Server:**

```powershell
dotnet run --project .\Server\Server.csproj
```

Giữ cửa sổ này mở. Server lắng nghe gRPC tại `http://localhost:5001`.

## 4. Gửi yêu cầu từ Client

Mở cửa sổ PowerShell thứ tư (hoặc dừng Client cũ rồi chạy lại), tại thư mục gốc:

```powershell
dotnet run --project .\Client\Client.csproj -- "Doan tham quan A" 25
```

Kết quả Client có mã phiếu `VP-...`; ở cửa sổ Worker sẽ xuất hiện cùng mã phiếu, tên đoàn và số người.

## 5. Kiểm tra lỗi dữ liệu

Tên đoàn để trống:

```powershell
dotnet run --project .\Client\Client.csproj -- "   " 25
```

Số người bằng 0:

```powershell
dotnet run --project .\Client\Client.csproj -- "Doan A" 0
```

Client phải báo `InvalidArgument`; Worker không nhận phiếu sai.

## 6. Đối chiếu 10 câu trong đề

1. `Protos/visitor.proto`: unary RPC `IssueVisitorPasses`, request có tên đoàn và số người, reply có mã phiếu.
2. `Server/Server.csproj` sinh mã server; `VisitorPassGrpcService` kế thừa lớp cơ sở; `Program.cs` đăng ký và ánh xạ gRPC.
3. `Client/Program.cs` nhận hai đối số, parse số người, gọi client stub và in mã phiếu.
4. Server kiểm tra chuỗi rỗng/khoảng trắng và số người nhỏ hơn 1; trả `InvalidArgument`.
5. Server tạo mã mới, JSON có mã phiếu, tên đoàn, số người; dùng cùng mã trong reply.
6. Server khai báo `visitor.passes`, publish qua default exchange (`exchange = ""`) với routing key `visitor.passes`.
7. Worker độc lập, tự khai báo queue và đăng ký consumer.
8. Worker deserialize JSON, in mã phiếu, tên đoàn, số người.
9. Client đặt deadline 3 giây, phân biệt `DeadlineExceeded` và `InvalidArgument`.
10. Worker tắt auto-ack; ack sau khi xử lý hợp lệ; JSON lỗi thì nack với `requeue=false`.

## 7. Nếu gặp lỗi

- `Connection refused` / không kết nối RabbitMQ: khởi động RabbitMQ trước.
- `Address already in use`: cổng 5001 đang được chương trình khác sử dụng; đóng Server cũ.
- `The framework 'Microsoft.NETCore.App', version '10.0.0' was not found`: cài .NET 10 Runtime/SDK.
- Không chạy lệnh từ thư mục gốc: dùng `cd C:\Users\admin\De01_CapTheKhachThamQuan` (điều chỉnh đường dẫn theo nơi bạn giải nén).

## Nộp bài

Nộp toàn bộ thư mục solution gồm `Client`, `Server`, `Worker`, `Protos`, các file `.csproj`, `Test02Starter.slnx` và cấu hình NuGet. Không chỉ nộp riêng một file `Program.cs`.
