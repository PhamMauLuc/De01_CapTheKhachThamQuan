# HÆ¯á»šNG DáºªN LÃ€M BÃ€I â€“ MÃƒ Äá»€ 01: Cáº¤P THáºº KHÃCH THAM QUAN

BÃ i lÃ m cÃ³ 3 project: Client, Server, Worker vÃ  há»£p Ä‘á»“ng dÃ¹ng chung `Protos/visitor.proto`.

## 1. Chuáº©n bá»‹

- CÃ i .NET 10 SDK.
- Khá»Ÿi Ä‘á»™ng RabbitMQ trÃªn mÃ¡y, Ä‘á»‹a chá»‰ máº·c Ä‘á»‹nh `localhost`.
- Giáº£i nÃ©n toÃ n bá»™ thÆ° má»¥c nÃ y. KhÃ´ng tÃ¡ch riÃªng cÃ¡c project khá»i thÆ° má»¥c gá»‘c.

Má»Ÿ PowerShell táº¡i thÆ° má»¥c `De01_CapTheKhachThamQuan` (thÆ° má»¥c cÃ³ file `Test02Starter.slnx`).

## 2. KhÃ´i phá»¥c vÃ  biÃªn dá»‹ch

Cháº¡y láº§n lÆ°á»£t:

```powershell
dotnet --version
dotnet restore .\Test02Starter.slnx
dotnet build .\Test02Starter.slnx --no-restore
```

Náº¿u mÃ¡y chá»‰ cÃ³ .NET 11 SDK, cÃ³ thá»ƒ thá»­ build báº±ng SDK Ä‘Ã³; project hiá»‡n Ä‘áº·t TargetFramework `net10.0`, nÃªn tá»‘t nháº¥t cÃ i .NET 10 SDK theo yÃªu cáº§u gÃ³i Starter.

## 3. Cháº¡y yÃªu cáº§u tá»« Running
\nMá»Ÿ PowerShell Ó†ê…¤Ñ£À·†î•ŒƒG†îÔ·†î|Ñ£†ê…¤Ñ£À·†î•Œ”ÀÅ}…ÁQ¡•-¡…¡Q¡…µEÕ…¹€¸-£Ñ¹œÑ£…´£†îmŒÁ³†ê¸³†ê…¤¯†î$Ñ¡§†îĞ¸