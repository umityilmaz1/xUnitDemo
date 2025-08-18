using FluentAssertions;
using Moq;

namespace App.Tests.Mock
{
    public class UserServiceTests
    {
        [Fact]
        public void GetUser_ShouldReturnUser_WhenUserExists()
        {
            // Arrange
            var repoMock = new Mock<IUserRepository>();
            var userId = Guid.NewGuid();
            var expectedUser = new User { Id = userId, Name = "Ümit" };

            repoMock
                .Setup(r => r.GetById(userId))
                .Returns(expectedUser);

            var service = new UserService(repoMock.Object);

            // Act
            var result = service.GetUser(userId);

            // Assert
            result.Should().Be(expectedUser);
        }

        [Fact]
        public void CreateUser_ShouldThrow_WhenNameIsEmpty()
        {
            // Arrange
            var repoMock = new Mock<IUserRepository>();
            var service = new UserService(repoMock.Object);

            var user = new User { Id = Guid.NewGuid(), Name = "" };

            // Act
            Action act = () => service.CreateUser(user);

            // Assert
            act.Should().Throw<ArgumentException>()
               .WithMessage("User name cannot be empty");

            // Act + Assert native library
            Assert.Throws<ArgumentException>(() => service.CreateUser(user));
        }

        [Fact]
        public void CreateUser_ShouldCallAdd_WhenUserIsValid()
        {
            // Arrange
            var repoMock = new Mock<IUserRepository>();
            var service = new UserService(repoMock.Object);

            var user = new User { Id = Guid.NewGuid(), Name = "Ali" };

            // Act
            service.CreateUser(user);

            // Assert
            repoMock.Verify(r => r.Add(user), Times.Once);

            // Assert v2
            repoMock.Verify(r => r.Add(
                It.Is<User>(u => u.Id == user.Id && u.Name == user.Name)
                ), Times.Once);
        }
    }
}
