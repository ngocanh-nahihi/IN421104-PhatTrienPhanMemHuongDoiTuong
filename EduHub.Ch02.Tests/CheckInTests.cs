using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class CheckInTests
{
    [Fact]
    public void Create_WithoutConfirmedRegistration_Throws()
    {
        // Arrange
        var pending = Registration.Create(Guid.NewGuid(), Guid.NewGuid());

        // Act
        var act = () => CheckIn.Create(pending, CheckInMethod.QrCode);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Create_WithConfirmedRegistration_Succeeds()
    {
        // Arrange
        var registration = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        registration.Confirm();

        // Act
        var checkIn = CheckIn.Create(registration, CheckInMethod.Manual);

        // Assert
        Assert.Equal(registration.Id, checkIn.RegistrationId);
        Assert.Equal(CheckInMethod.Manual, checkIn.Method);
    }
}
