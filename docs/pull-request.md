# Pull Request Ch02

https://github.com/ngocanh-nahihi/IN421104-PhatTrienPhanMemHuongDoiTuong/pull/2

Phạm Ngọc Anh · ĐHCNTT24D-IT · MSSV: 0024419019

**Title:** `feat(ch02): refactor EduHub with SOLID and four design patterns`

**Base:** `main` ← **Compare:** `ch02/0024419019`

## What (đã làm gì)

- Thay `ClubManager` bằng `ClubService`, `EventService`, `ReportService`; mọi dependency đi qua interface và được inject qua constructor.
- Tách `IClubReader`/`IClubRepository`, `IEventPlanner`/`IEventRegistration`/`IEventCheckIn`/`IEventQuery`/`IEventPublisher`, `IAppLogger`, `INotificationService`, `IReportStrategy`.
- Giữ nguyên 5 entity Domain của Ch01, với `private set`, factory `Create(...)` và method hành vi (`Confirm`, `Cancel`, `AddMember`, `HasCapacity`, ...).
- Thêm 4 pattern: **Factory** (`NotificationServiceFactory`), **Decorator** (`LoggingClubRepository`), **Strategy** (Console/CSV), **Observer** (`LogNotifier`, `EmailNotifier`).
- Thêm 11 unit test xUnit theo Arrange–Act–Assert và tài liệu phân tích SOLID (`docs/solid-analysis.md`).

## Why (vì sao)

`ClubManager` là God class: vừa validate, lưu, ghi file, gửi email, in báo cáo. Khó đọc, khó test và muốn thêm kênh SMS/Slack thì phải sửa code cũ (vi phạm SRP, OCP, DIP, ISP/LSP). Refactor giúp thêm kênh/log/định dạng mới chỉ bằng thêm class, và test Domain tách biệt khỏi Console/File.

## How to test

```bash
dotnet build EduHub.Ch02.slnx
dotnet test EduHub.Ch02.slnx     # 11 passed, 0 failed
dotnet run --project EduHub.Ch02.csproj
```

`dotnet run` in 5 khối: tạo CLB (có dòng `[repo]` của Decorator), tạo sự kiện (2 Observer `[LOG]` + `[EMAIL]`), báo cáo CSV/Console (Strategy), thử 3 kênh (Factory), và 3 trường hợp dữ liệu sai bị domain chặn.

## Checklist

- [x] Nhánh riêng `ch02/0024419019`, rebase lên `origin/main`
- [x] ≥ 5 commit Conventional Commits (7 commit)
- [x] `dotnet build` và `dotnet test` xanh
- [x] Mô tả what / why / how to test
- [x] ≥ 2 nhận xét review trên chính PR

## 2 nhận xét review sẽ để lại trên PR

1. `ReportService.CollectStats()`: hiện dùng `Any(...)` bên trong `Count(...)` để lọc check-in theo CLB. Với dữ liệu demo thì ổn, nhưng khi lớn lên nên đưa ra `Dictionary<Guid, Guid>` ánh xạ `registrationId -> clubId` để giảm độ phức tạp. Mình sẽ đổi nếu thầy thấy cần.
2. `Club.Members` là `IReadOnlyList<Member>` và chỉ thêm qua `AddMember()` — mình cố tình giữ quan hệ này trong Domain. Nếu thầy muốn `IMemberRepository` quản lý hoàn toàn quan hệ CLB–thành viên thì mình tách tiếp ở commit mới, vẫn không đổi hành vi demo.
