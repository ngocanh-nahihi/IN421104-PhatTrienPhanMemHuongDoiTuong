namespace EduHub.Ch02.Models;

public sealed record ClubStat(
    string ClubName,
    int Members,
    int Events,
    int Registered,
    int CheckedIn);
