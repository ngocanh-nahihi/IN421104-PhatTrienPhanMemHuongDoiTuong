namespace EduHub.Ch02.Models;

/// <summary>Dữ liệu thống kê của một CLB — đầu vào cho IReportStrategy.</summary>
public sealed record ClubStat(
    string ClubName,
    int Members,
    int Events,
    int Registered,
    int CheckedIn);
