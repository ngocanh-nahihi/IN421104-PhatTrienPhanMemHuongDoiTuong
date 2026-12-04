# EduHub — Ch03: Clean Architecture & REST API

Phạm Ngọc Anh · ĐHCNTT24D-IT · MSSV 0024419019

Bài tập cuối chương 3: chuyển EduHub sang 4 lớp Domain / Application / Infrastructure / Presentation, thêm REST API có Swagger và unit test dùng Moq.

## Cấu trúc

| Project | Vai trò |
| --- | --- |
| `EduHub.Domain` | Entity `Club`, `Member` và các interface repository. Không tham chiếu project nào khác. |
| `EduHub.Application` | Các command/query handler cho Club và Member. |
| `EduHub.Infrastructure` | `InMemoryClubRepository`, `InMemoryMemberRepository` — implementation tạm bằng danh sách static. |
| `EduHub.API` | Controller, DI container và Swagger. |
| `EduHub.Tests` | 6 unit test xUnit + Moq cho lớp Application. |

Chiều phụ thuộc luôn hướng vào Domain: `API → Application/Infrastructure → Application → Domain`.

## Chạy API

```bash
dotnet run --project EduHub.API
```

Mở `http://localhost:5127/swagger` để xem và thử các endpoint. Dữ liệu lưu trong bộ nhớ, khởi động lại là sạch.

| Method | Route | Kết quả |
| --- | --- | --- |
| GET | `/api/clubs` | 200 — danh sách CLB |
| GET | `/api/clubs/{id}` | 200 / 404 |
| POST | `/api/clubs` | 201 kèm `Location` / 400 khi tên rỗng hoặc quá 50 ký tự |
| DELETE | `/api/clubs/{id}` | 204 / 404 |
| GET | `/api/members` | 200 — danh sách thành viên |
| GET | `/api/members/{id}` | 200 / 404 |
| POST | `/api/members` | 201 / 400 khi tên, email hoặc MSSV sai |

## Chạy test

```bash
dotnet build EduHub.sln
dotnet test EduHub.sln
```

Kết quả: `Passed: 6, Failed: 0`. Các test kiểm tra cả kết quả trả về lẫn việc repository có được gọi đúng số lần không, không cần database thật.

Chương 4 sẽ thay repository in-memory bằng EF Core + PostgreSQL; khi đó chỉ cần đổi một dòng đăng ký DI trong `Program.cs`.
