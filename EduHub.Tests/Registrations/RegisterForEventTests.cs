using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private static readonly Guid EventId = Guid.NewGuid();
    private static readonly Guid MemberId = Guid.NewGuid();

    private static RegisterForEventCommandHandler Handler(
        Mock<IEventRepository> events, Mock<IRegistrationRepository> registrations, Mock<IUnitOfWork> uow)
        => new(events.Object, registrations.Object, uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

    private static Mock<IEventRepository> ExistingEvent(int capacity = 10)
    {
        var mock = new Mock<IEventRepository>();
        var ev = Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), capacity);
        mock.Setup(r => r.GetByIdAsync(EventId, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        return mock;
    }

    private static Mock<IRegistrationRepository> Registrations(bool exists = false, int active = 0)
    {
        var mock = new Mock<IRegistrationRepository>();
        mock.Setup(r => r.MemberExistsAsync(MemberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        mock.Setup(r => r.ExistsAsync(MemberId, EventId, It.IsAny<CancellationToken>())).ReturnsAsync(exists);
        mock.Setup(r => r.CountActiveByEventIdAsync(EventId, It.IsAny<CancellationToken>())).ReturnsAsync(active);
        return mock;
    }

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        var events = ExistingEvent();
        var registrations = Registrations();
        var uow = new Mock<IUnitOfWork>();
        var handler = Handler(events, registrations, uow);

        var result = await handler.HandleAsync(new RegisterForEventCommand(MemberId, EventId));

        Assert.Equal(MemberId, result.MemberId);
        Assert.Equal(EventId, result.EventId);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        var events = new Mock<IEventRepository>();
        var registrations = Registrations();
        var uow = new Mock<IUnitOfWork>();
        var handler = Handler(events, registrations, uow);

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.HandleAsync(new RegisterForEventCommand(MemberId, EventId)));
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        var events = ExistingEvent();
        var registrations = Registrations(exists: true);
        var uow = new Mock<IUnitOfWork>();
        var handler = Handler(events, registrations, uow);

        await Assert.ThrowsAsync<ConflictException>(
            () => handler.HandleAsync(new RegisterForEventCommand(MemberId, EventId)));
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRuleAndDoesNotSave()
    {
        var events = ExistingEvent(capacity: 2);
        var registrations = Registrations(active: 2);
        var uow = new Mock<IUnitOfWork>();
        var handler = Handler(events, registrations, uow);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => handler.HandleAsync(new RegisterForEventCommand(MemberId, EventId)));
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
