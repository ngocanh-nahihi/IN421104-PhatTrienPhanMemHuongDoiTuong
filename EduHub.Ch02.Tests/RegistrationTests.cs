using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class RegistrationTests
{
    [Fact]
    public void Confirm_AfterCancel_Throws()
    {
        // Arrange
        var registration = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        registration.Cancel();

        // Act
        var act = () => registration.Confirm();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(RegistrationStatus.Cancelled, registration.Status);
    }

    [Fact]
    public void Cancel_Twice_Throws()
    {
        // Arrange
        var registration = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        registration.Cancel();

        // Act
        var act = () => registration.Cancel();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
