using EduHub.Application.Clubs.Commands;
using EduHub.Application.Clubs.Queries;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class ClubHandlersTests
{
    [Fact]
    public async Task CreateClub_WithValidData_ReturnsClubAndSavesOnce()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("Tech Club", "Câu lạc bộ công nghệ");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateClub_WithEmptyName_ThrowsAndDoesNotSave()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(new CreateClubCommand("", "Description")));

        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateClub_WithNameTooLong_ThrowsAndDoesNotSave()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(new CreateClubCommand(new string('a', 51), "Description")));

        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetClubById_WhenIdExists_ReturnsCorrectClub()
    {
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        Assert.NotNull(result);
        Assert.Equal(club.Id, result!.Id);
        Assert.Equal("Tech Club", result.Name);
    }

    [Fact]
    public async Task GetClubById_WhenIdMissing_ReturnsNull()
    {
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        var result = await handler.HandleAsync(new GetClubByIdQuery(Guid.NewGuid()));

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteClub_WhenIdMissing_ThrowsKeyNotFoundException()
    {
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Club?)null);
        var handler = new DeleteClubCommandHandler(mockRepo.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.HandleAsync(new DeleteClubCommand(Guid.NewGuid())));

        mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
