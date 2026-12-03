using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class EventTests
{
    [Fact]
    public void Create_WithNonPositiveCapacity_Throws()
    {
        // Arrange
        var clubId = Guid.NewGuid();

        // Act
        var act = () => Event.Create(clubId, "Workshop SOLID", DateTime.UtcNow, 0);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void HasCapacity_AtCapacity_ReturnsFalse()
    {
        // Arrange
        var ev = Event.Create(Guid.NewGuid(), "Workshop SOLID", DateTime.UtcNow, 2);

        // Act
        var result = ev.HasCapacity(2);

        // Assert
        Assert.False(result);
    }
}
