# Phân tích vi phạm SOLID trong `ClubManager` — Bài tập Ch02

Phạm Ngọc Anh · ĐHCNTT24D-IT · MSSV: **0024419019** · Nhánh: `ch02/0024419019` · Học phần: IN4211 (Chương 2)

## 1. Đoạn mã "trước" (dựng lại từ starter/slide của đề)

`ClubManager.cs` của starter là một *God class*: một class ôm cả kiểm tra dữ liệu, lưu CLB/thành viên, ghi log, gửi thông báo và in báo cáo. Đoạn dưới đây tái dựng các đoạn mã đó (đánh số dòng để tiện đối chiếu):

```csharp
 1  public class ClubManager
 2  {
 3      private readonly List<Club> _clubs = new();
 4      private readonly List<Member> _members = new();
 5
 6      public void CreateClub(string name, string email)
 7      {
 8          if (string.IsNullOrWhiteSpace(name))
 9              throw new ArgumentException("Tên CLB không được trống");      // (A) kiểm tra
10          var club = new Club { Id = Guid.NewGuid(), Name = name };
11          _clubs.Add(club);                                                  // (A) lưu
12          File.AppendAllText("club-log.txt", $"Created: {name}\n");         // (A) ghi log
13          Console.WriteLine($"Sending email to {email}");                   // (A) thông báo
14      }
15
16      public void AddMember(Guid clubId, string name, string email)
17      {
18          var club = _clubs.First(c => c.Id == clubId);
19          var member = new Member { Id = Guid.NewGuid(), Name = name, Email = email };
20          club.Members.Add(member);
21          File.AppendAllText("club-log.txt", $"Added: {name}\n");
22      }
23
24      public void Notify(string email, string message)
25      {
26          if (email.Contains("@gmail.com"))                                 // (B) if/else theo kênh
27              Console.WriteLine($"Sending Gmail notification to {email}");
28          else if (email.Contains("@yahoo.com"))
29              Console.WriteLine($"Sending Yahoo notification to {email}");
30          else
31              Console.WriteLine($"Sending generic email to {email}");
32      }
33
34      public string ExportReport()
35      {
36          var lines = _clubs.Select(c => $"{c.Name}|{c.Members.Count}");
37          foreach (var line in lines) Console.WriteLine(line);               // (E) in thẳng Console
38          return string.Join("\n", lines);
39      }
40  }
```

## 2. Bảng vi phạm (6 vi phạm, vượt mức tối thiểu 4)

| # | Dòng | Nguyên lý | Vi phạm cụ thể | Hậu quả | Cách sửa trong bài làm |
|---|------|-----------|----------------|---------|------------------------|
| 1 | 6–14 | **SRP** | `CreateClub` vừa validate, vừa tạo/lưu, vừa ghi file, vừa gửi email | 4 lý do phải sửa cùng một class; mỗi lần đổi kênh thông báo lại đụng logic tạo CLB | `Club.Create(...)` tự validate; `ClubService` chỉ điều phối; `IClubRepository` lưu; `IAppLogger` ghi log; `INotificationService` gửi tin |
| 2 | 18–21 | **SRP** | `AddMember` tự `new Member`, tự sửa danh sách trong `Club` và tự ghi log | Domain bị thao tục trực tiếp từ bên ngoài (`public set`), không kiểm soát luật nghiệp vụ | `Member.Create(...)` + `club.AddMember(...)` (method hành vi, `private set`); repository và logger tách riêng |
| 3 | 26–31 | **OCP** | Chuỗi `if/else` chọn kênh theo domain email | Thêm SMS/Slack phải mở `ClubManager` sửa; dễ sai và không test được từng kênh | `INotificationService` + `EmailNotificationService` / `SmsNotificationService` / `SlackNotificationService`; thêm kênh = thêm class + 1 nhánh trong `NotificationServiceFactory` (Factory) |
| 4 | 3–4, 10–11 | **DIP** | Class cấp cao tự `new List<>`, tự gọi `File.AppendAllText` và `Console.WriteLine` | Không thể thay repository bằng bản giả khi test; muốn ghi log ra file phải sửa logic | `ClubService`, `EventService`, `ReportService` nhận `IClubRepository`, `IMemberRepository`, `IAppLogger`, `INotificationService` qua constructor; `Program.cs` là **composition root** duy nhất dùng `new` class cụ thể |
| 5 | 3–4 | **ISP / LSP** | Một kho dữ liệu "béo" ôm mọi thao tác; nếu tách bản `ReadOnlyClubRepository` mà vẫn ký `IClubRepository` thì `Add()` phải `throw NotSupportedException`, phá vỡ hợp đồng | Code gọi `repo.Add(...)` bị sập khi thay bản cụ thể; class bị ép cài method không dùng | Tách `IClubReader` (GetAll/GetById) và `IClubRepository : IClubReader` (Add); tách `IEventPlanner`, `IEventRegistration`, `IEventCheckIn`, `IEventQuery` để mỗi bên chỉ ký phần mình cần |
| 6 | 36–38 | **SRP / OCP** | `ExportReport` vừa tính toán, vừa in ra Console, format bị khóa cứng | Muốn xuất CSV/JSON phải sửa method; không tách được "tính stats" và "trình bày" | `ReportService.CollectStats()` trả `ClubStat`; `IReportStrategy.Render(stats)` với `ConsoleReportStrategy` và `CsvReportStrategy` (Strategy) |

## 3. Ánh xạ từ vi phạm → lớp trong đáp án

| Trách nhiệm cũ | Lớp/interface mới | Pattern |
|----------------|-------------------|---------|
| Kiểm tra dữ liệu | `Domain/*` (`Club.Create`, `Member.Create`, `Event.Create`, `Registration.Confirm/Cancel`, `CheckIn.Create`) | — |
| Điều phối nghiệp vụ | `ClubService : IClubService`, `EventService` | DIP |
| Lưu CLB/thành viên | `InMemoryClubRepository`, `InMemoryMemberRepository` | DIP |
| Ghi log | `IAppLogger` → `ConsoleLogger`; `LoggingClubRepository` | **Decorator** |
| Gửi thông báo | `INotificationService` → Email/SMS/Slack; `NotificationServiceFactory` | **Factory** + OCP |
| Báo sự kiện mới | `IEventObserver` → `LogNotifier`, `EmailNotifier` | **Observer** |
| Xuất báo cáo | `ReportService` + `IReportStrategy` → Console/CSV | **Strategy** |

## 4. Nguyên tắc khi refactor

- Giữ **nguyên chức năng**: tạo CLB → thêm thành viên → tạo sự kiện → đăng ký → xác nhận → check-in → báo cáo.
- **Đổi cấu trúc, không đổi hành vi** người dùng thấy được; chỉ đổi cách các class hợp tác.
- Mọi dependency đều đi qua interface và được **inject qua constructor**; class cụ thể chỉ xuất hiện ở `Program.cs`.
- Refactor xong chạy `dotnet build` và `dotnet test` (xUnit, Arrange–Act–Assert) trước khi commit.
