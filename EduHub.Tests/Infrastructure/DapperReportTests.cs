using EduHub.Domain.Entities;
using EduHub.Infrastructure.Reports;
using EduHub.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests.Infrastructure;

public class DapperReportTests
{
    [Fact]
    public async Task Report_CountsOnlyActiveRegistrationsAndKeepsEmptyEvents()
    {
        await using var db = await SqliteDb.CreateAsync();
        await db.SeedAsync();
        var member = await db.Members.FirstAsync();
        var hackathon = await db.Events.SingleAsync(e => e.Name == "Hackathon nhỏ");
        var registration = Registration.Create(member.Id, hackathon.Id);
        db.Registrations.Add(registration);
        await db.SaveChangesAsync();

        var query = new DapperEventReportQuery(db);
        var rows = await query.GetRegistrationSummaryAsync(0);

        Assert.Equal(2, rows.Count);
        var row = rows.Single(r => r.EventName == "Hackathon nhỏ");
        Assert.Equal(1, row.Registered);
        Assert.Equal(50, row.FillRate);
        Assert.Contains(rows, r => r.EventName == "Workshop .NET 10" && r.Registered == 0);

        registration.Cancel();
        await db.SaveChangesAsync();

        rows = await query.GetRegistrationSummaryAsync(0);
        Assert.Equal(0, rows.Single(r => r.EventName == "Hackathon nhỏ").Registered);
    }
}
