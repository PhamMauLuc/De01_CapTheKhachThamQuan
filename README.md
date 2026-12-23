# Mã đề 01 – Cấp thẻ khách tham quan

Bài làm gồm 3 project: `Client`, `Server`, `Worker` và hợp đồng gRPC dùng chung tại `Protos/visitor.proto`.

## Yêu cầu

- .NET 10 SDK
- RabbitMQ đang chạy tại `localhost` (cổng mặc định 5672)
- Kết nối Internet ở lần đầu `dotnet restore` để tải các gói NuGet

## Khôi phục và build

Mở PowerShell tại thư mục chứa `Test02Starter.slnx` và chạy:

```powershell
dotnet restore .\Test02Starter.slnx
dotnet build .\Test02Starter.slnx --no-restore
```

## Chạy bài

Mở 3 cửa sổ PowerShell, đều tại thư mục gốc của solution.

Cửa sổ 1: bảo đảm RabbitMQ đang chạy.

Cửa sổ 2 – Worker:

```powershell
dotnet run --project .\Worker\Worker.csproj
```

Cửa sổ 3 – Server:

```powershell
dotnet run --project .\Server\Server.csproj
```

Client chạy từ một cửa sổ PowerShell khác:

```powershell
dotnet run --project .\Client\Client.csproj -- "Doan tham quan A" 25
```

Server dùng gRPC HTTP/2 tại `http://localhost:5001`; Worker nhận thông điệp từ queue `visitor.passes`.
Xem `README_HUONG_DAN.md` để biết hướng dẫn chi tiết và cách kiểm tra dữ liệu không hợp lệ.
