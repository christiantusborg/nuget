using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetSessionIdTests
    {
        [Fact]
        public void GetSessionId_ReturnsGuid_WhenSessionIdClaimIsValid()
        {
            // Arrange
            var validGuid = Guid.NewGuid();
            var claims = new[] { new Claim("SessionId", validGuid.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetSessionId();

            // Assert
            Assert.Equal(validGuid, result);
        }

        [Fact]
        public void GetSessionId_ReturnsEmptyGuid_WhenSessionIdClaimIsInvalid()
        {
            // Arrange
            var claims = new[] { new Claim("SessionId", "invalid-guid") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetSessionId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }

        [Fact]
        public void GetSessionId_ReturnsEmptyGuid_WhenSessionIdClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetSessionId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }
    }
}