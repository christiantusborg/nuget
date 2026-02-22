using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetUserIdTests
    {
        [Fact]
        public void GetUserId_ReturnsGuid_WhenUserIdClaimIsValid()
        {
            // Arrange
            var validGuid = Guid.NewGuid();
            var claims = new[] { new Claim("userId", validGuid.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetUserId();

            // Assert
            Assert.Equal(validGuid, result);
        }

        [Fact]
        public void GetUserId_ReturnsEmptyGuid_WhenUserIdClaimIsInvalid()
        {
            // Arrange
            var claims = new[] { new Claim("userId", "invalid-guid") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetUserId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }

        [Fact]
        public void GetUserId_ReturnsEmptyGuid_WhenUserIdClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetUserId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }
    }
}