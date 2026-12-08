# EduHub — Ch04: EF Core, PostgreSQL và Full API

Phạm Ngọc Anh · ĐHCNTT24D-IT · MSSV 0024419019

Chương 4 nối tiếp khung Clean Architecture của chương 3: thay repository in-memory bằng EF Core + PostgreSQL, thêm CRUD đầy đủ, phân trang, DTO, đăng ký sự kiện, báo cáo Dapper, lỗi chuẩn ProblemDetails và log Serilog.

## Chạy

```bash
docker compose up -d                       # PostgreSQL 16, cổng 5432 (đổi DB_PORT nếu bị chiếm)
dotnet build EduHub.sln
dotnet test EduHub.sln
dotnet ef migrations add Init --project EduHub.Infrastructure --startup-project EduHub.API  # đã có sẵn
dotnet run --project EduHub.API --urls http://localhost:5000
```

Mở `http://localhost:5000/swagger`. Ở Development, app tự chạy migration và `SeedAsync` (3 CLB, 3 thành viên, 2 sự kiện; Hackathon chỉ 2 chỗ). Chạy lại không nhân đôi dữ liệu. Khi deploy thật nên tắt `Database:AutoMigrate` và chạy migration ở bước triển khai.

## Endpoint

| Nhóm | Route |
| --- | --- |
| Clubs | `GET/POST /api/clubs`, `GET/PUT/DELETE /api/clubs/{id}`, `?search=&page=&pageSize=` |
| Events | `GET/POST /api/events`, `GET/PUT/DELETE /api/events/{id}`, `?clubId=&search=&page=&pageSize=` |
| Registrations | `POST/GET /api/events/{id}/registrations`, `DELETE /api/events/{id}/registrations/{registrationId}` |
| Reports | `GET /api/reports/events?minRegistered=0` |

Đăng ký sự kiện trả **404** khi thiếu sự kiện/thành viên, **409** khi trùng, **400** khi hết chỗ. Mọi lỗi đi qua `GlobalExceptionHandler` thành `application/problem+json` kèm `traceId`. Dữ liệu trả về là DTO; entity không ra khỏi Application.

## Test

`dotnet test EduHub.sln` → **13 passed, 0 failed**. Gồm: luật đăng ký (Moq), repository + unique index + seeding (SQLite in-memory), báo cáo Dapper (SQLite in-memory) và ánh xạ exception sang ProblemDetails (`DefaultHttpContext`). Không cần PostgreSQL thật để chạy test.

## Hai câu hỏi thiết kế

**1. Sao có `IEventRepository` mà không có `IMemberRepository` hay `IRepository<T>`?**
Event là nơi có luật nghiệp vụ và truy vấn tìm kiếm/phân trang cần mock, nên đáng có interface riêng. Member chỉ được kiểm tra tồn tại trong `IRegistrationRepository.MemberExistsAsync` và join vào danh sách đăng ký — thêm một interface chỉ với một hàm dùng ở một chỗ là thừa. `IRepository<T>` kiểu generic thì lại quá chung: nó ép mọi entity cùng một tập `Get/Add/Delete`, không diễn đạt được `SearchAsync(clubId, search, skip, take)` hay câu join báo cáo, và làm lộ thao tác ghi lên tầng không nên có quyền đó.

**2. `IUnitOfWork` có cần khi `DbContext` đã là Unit of Work?**
Vẫn giữ: Application chỉ phụ thuộc interface của Domain, không biết EF Core, và handler gọi `SaveChangesAsync` đúng một lần nên mọi thay đổi trong một request nằm trong một giao dịch. Nếu nhóm chấp nhận cho Application tham chiếu EF Core và tự quản lý transaction, bỏ được — nhưng khi đó chương sau đổi provider database sẽ chạm vào nhiều chỗ hơn. Trong EduHub thì `EfUnitOfWork` chỉ là một lớp mỏng gọi `db.SaveChangesAsync(ct)`.
