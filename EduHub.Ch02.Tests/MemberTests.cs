using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests;

public class MemberTests
{
    [Fact]
    public void Create_WithInvalidEmail_Throws()
    {
        // Arrange
        var badEmail = "khong-co-at";

        // Act
        var act = () => Member.Create("Phạm Ngọc Anh", badEmail, "0024419019");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Deactivate_ChangesStatusAndActiveFlag()
    {
        // Arrange
        var member = Member.Create("Phạm Ngọc Anh", "0024419019@student.dthu.edu.vn", "0024419019");
        Assert.True(member.IsActive());

        // Act
        member.Deactivate();

        // Assert
        Assert.Equal(MemberStatus.Inactive, member.Status);
        Assert.False(member.IsActive());
    }
}
