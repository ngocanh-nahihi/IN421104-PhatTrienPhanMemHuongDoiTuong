using System.Text;
using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure;
using EduHub.Ch02.Models;
using EduHub.Ch02.Patterns.Decorator;
using EduHub.Ch02.Patterns.Factory;
using EduHub.Ch02.Patterns.Observer;
using EduHub.Ch02.Patterns.Strategy;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;

// ============================================================
// Composition root: nơi DUY NHẤT dùng new cho class cụ thể.
// Đổi logger/repository/notifier ở đây, service không phải sửa.
// ============================================================
IAppLogger logger = new ConsoleLogger();

INotificationServiceFactory channelFactory = new NotificationServiceFactory();
INotificationService notifier = channelFactory.Create(NotificationChannel.Email);

IClubRepository clubRepo = new LoggingClubRepository(   // Decorator
    new InMemoryClubRepository(), logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();

IClubService clubService = new ClubService(clubRepo, memberRepo, notifier, logger);

var eventService = new EventService(clubRepo, logger);
IEventPublisher publisher = eventService;
publisher.Subscribe(new LogNotifier(logger));                                  // Observer 1
publisher.Subscribe(new EmailNotifier(notifier, "a@student.dthu.edu.vn"));      // Observer 2
IEventPlanner planner = eventService;
IEventRegistration registration = eventService;
IEventCheckIn checkInService = eventService;
IEventQuery eventQuery = eventService;

IReportService reportService = new ReportService(clubRepo, eventQuery);

// ============================================================
// 1. Tạo CLB và thêm thành viên
// ============================================================
Console.WriteLine("== 1. Tạo CLB ==");
var club = clubService.CreateClub(
    "Tech Club", "Câu lạc bộ Công nghệ Thông tin ĐH Đồng Tháp",
    "president@student.dthu.edu.vn");
Console.WriteLine($"Đã tạo CLB '{club.Name}'.");

var m1 = Member.Create("Phạm Ngọc Anh", "0024419019@student.dthu.edu.vn", "0024419019");
var m2 = Member.Create("Thành viên B", "memberb@student.dthu.edu.vn", "0024419002");
var m3 = Member.Create("Thành viên C", "memberc@student.dthu.edu.vn", "0024419003");
clubService.AddMember(club.Id, m1);
clubService.AddMember(club.Id, m2);
clubService.AddMember(club.Id, m3);
Console.WriteLine($"Đã thêm {club.MemberCount()} thành viên vào CLB.");

// ============================================================
// 2. Observer: tạo sự kiện -> mọi observer đã đăng ký được báo
// ============================================================
Console.WriteLine("\n== 2. Observer: tạo sự kiện -> 2 observer được báo ==");
var ev = planner.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20), 50);

// ============================================================
// 3. Strategy: đăng ký, check-in rồi xuất báo cáo theo định dạng
// ============================================================
Console.WriteLine("\n== 3. Strategy: báo cáo CSV ==");
var r1 = registration.Register(ev.Id, m1.Id);
var r2 = registration.Register(ev.Id, m2.Id);
var r3 = registration.Register(ev.Id, m3.Id);
registration.Confirm(r1.Id);
registration.Confirm(r2.Id);
registration.Cancel(r3.Id);
checkInService.CheckIn(r1.Id, CheckInMethod.QrCode);

Console.WriteLine(reportService.Generate(new CsvReportStrategy()));
Console.WriteLine("\n-- Cùng dữ liệu, strategy Console --");
Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));

// ============================================================
// 4. Factory: tạo kênh thông báo theo yêu cầu lúc chạy
// ============================================================
Console.WriteLine("\n== 4. Factory: tạo kênh thông báo theo yêu cầu ==");
foreach (var channel in Enum.GetValues<NotificationChannel>())
    channelFactory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử kênh {channel}");

// ============================================================
// 5. Kiểm tra dữ liệu sai: luật nằm trong domain, không ở service
// ============================================================
Console.WriteLine("\n== 5. Kiểm tra dữ liệu sai ==");
try
{
    Club.Create("   ", "Tên trống");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[Bắt lỗi thành công]: {ex.Message}");
}

try
{
    registration.Confirm(r3.Id); // phiếu đã Cancel -> không Confirm lại được
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Bắt lỗi thành công]: {ex.Message}");
}

try
{
    checkInService.CheckIn(r2.Id, "FakeMethod");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[Bắt lỗi thành công]: {ex.Message}");
}
