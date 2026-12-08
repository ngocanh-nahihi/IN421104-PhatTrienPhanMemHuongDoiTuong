using EduHub.Domain.Entities;
using EduHub.Infrastructure.Repositories;
using EduHub.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests.Infrastructure;

public class RepositoryTests
{
    [Fact]
    public async Task ClubSearch_FiltersOrdersAndPaginates()
    {
        await using var db = await SqliteDb.CreateAsync();
        await db.SeedAsync();
        var repo = new EfClubRepository(db);

        var (items, total) = await repo.SearchAsync("clb", skip: 1, take: 1);

        Assert.Equal(3, total);
        var item = Assert.Single(items);
        Assert.Equal("CLB Lập trình", item.Name);
    }

    [Fact]
    public async Task EventSearch_FiltersByClub()
    {
        await using var db = await SqliteDb.CreateAsync();
        await db.SeedAsync();
        var club = await db.Clubs.SingleAsync(c => c.Name == "CLB Lập trình");
        var repo = new EfEventRepository(db);

        var (items, total) = await repo.SearchAsync(club.Id, null, 0, 10);

        Assert.Equal(1, total);
        Assert.Equal("Workshop .NET 10", Assert.Single(items).Name);
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        await using var db = await SqliteDb.CreateAsync();

        await db.SeedAsync();
        await db.SeedAsync();

        Assert.Equal(3, await db.Clubs.CountAsync());
        Assert.Equal(2, await db.Events.CountAsync());
        Assert.Equal(3, await db.Members.CountAsync());
    }

    [Fact]
    public async Task DuplicateRegistration_IsRejectedByUniqueIndex()
    {
        await using var db = await SqliteDb.CreateAsync();
        await db.SeedAsync();
        var member = await db.Members.FirstAsync();
        var ev = await db.Events.FirstAsync();
        var repo = new EfRegistrationRepository(db);

        repo.Add(Registration.Create(member.Id, ev.Id));
        await db.SaveChangesAsync();
        Assert.True(await repo.ExistsAsync(member.Id, ev.Id));
        Assert.Equal(1, await repo.CountActiveByEventIdAsync(ev.Id));

        repo.Add(Registration.Create(member.Id, ev.Id));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
