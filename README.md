# IN4211 — Ch02: Refactoring EduHub theo SOLID & Design Patterns

Phạm Ngọc Anh · ĐHCNTT24D-IT · MSSV: **0024419019** · Nhánh nộp bài: `ch02/0024419019` · CLO1, CLO2, CLO4, CLO5

Bài tập chương 2: thay thế `ClubManager` (God class) bằng các class nhỏ giao tiếp qua interface, áp dụng 4 pattern trọng tâm và viết unit test cho Domain.

## Chạy và kiểm tra

```bash
dotnet build EduHub.Ch02.slnx
dotnet test EduHub.Ch02.slnx
dotnet run --project EduHub.Ch02.csproj
```

Kết quả `dotnet run` có 5 khối: tạo CLB, Observer, Strategy, Factory, kiểm tra dữ liệu sai.
Các dòng `[repo]` là Decorator ghi log; `[LOG]` và `[EMAIL]` là hai Observer.

## Cấu trúc

| Thư mục | Vai trò |
|---------|---------|
| `Domain/` | 5 entity: `Member`, `Club`, `Event`, `Registration`, `CheckIn` (private set, factory `Create`, method hành vi) |
| `Abstractions/` | Hợp đồng: `IAppLogger`, `INotificationService`, repository, `IClubService`, các interface sự kiện nhỏ, `IReportStrategy`, Factory contract |
| `Infrastructure/` | Cài đặt cụ thể: logger Console, repository in-memory, 3 kênh thông báo |
| `Services/` | `ClubService`, `EventService`, `ReportService` — chỉ điều phối, nhận dependency qua constructor |
| `Patterns/Factory/` | `NotificationServiceFactory` chọn kênh theo `NotificationChannel` |
| `Patterns/Decorator/` | `LoggingClubRepository` bọc repository để ghi log, không sửa class gốc |
| `Patterns/Strategy/` | `ConsoleReportStrategy`, `CsvReportStrategy` |
| `Patterns/Observer/` | `LogNotifier`, `EmailNotifier` được `EventService` báo khi có sự kiện mới |
| `EduHub.Ch02.Tests/` | 11 test xUnit theo Arrange–Act–Assert |
| `docs/solid-analysis.md` | 6 vi phạm SOLID của `ClubManager` + cách sửa |
| `docs/pull-request.md` | Bản nháp mô tả Pull Request và 2 nhận xét review |

## Ánh xạ SOLID → code

| Nguyên lý | Trước (ClubManager) | Sau |
|-----------|---------------------|-----|
| SRP | `CreateClub` vừa validate, lưu, log, gửi tin | `Club.Create` + `ClubService` + repository + `IAppLogger` + `INotificationService` |
| OCP | `if/else` Gmail/Yahoo | Mỗi kênh một class + Factory |
| LSP/ISP | Một kho/service "béo" | `IClubReader` / `IClubRepository`; `IEventPlanner` / `IEventRegistration` / `IEventCheckIn` / `IEventQuery` |
| DIP | `new`, `File`, `Console` ngay trong logic | Constructor injection; `Program.cs` là composition root |

## Git

Nhánh `ch02/0024419019` được tạo từ `origin/main` mới nhất. Các commit theo Conventional Commits:

1. `docs(ch02): analyze SOLID violations in ClubManager`
2. `feat(domain): add EduHub entities with guarded factories`
3. `refactor(club): split ClubManager into services and interfaces`
4. `feat(patterns): add factory, decorator, strategy and observer`
5. `test(domain): add xUnit tests with Arrange-Act-Assert`
6. `feat(app): add composition root and Ch02 demo`
7. `docs(ch02): draft pull request description and review notes`

Sau khi rebase lên `origin/main`, push nhánh và mở Pull Request về `main` theo `docs/pull-request.md`.
