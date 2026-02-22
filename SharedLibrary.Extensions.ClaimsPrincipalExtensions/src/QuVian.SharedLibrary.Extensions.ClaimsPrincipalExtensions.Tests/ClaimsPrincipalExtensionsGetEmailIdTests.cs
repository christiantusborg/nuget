using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetEmailIdTests
    {
        [Fact]
        public void GetEmailId_ReturnsGuid_WhenEmailClaimIsValid()
        {
            // Arrange
            var validGuid = Guid.NewGuid();
            var claims = new[] { new Claim(ClaimTypes.Email, validGuid.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetEmailId();

            // Assert
            Assert.Equal(validGuid, result);
        }

        [Fact]
        public void GetEmailId_ReturnsEmptyGuid_WhenEmailClaimIsInvalid()
        {
            // Arrange
            var claims = new[] { new Claim(ClaimTypes.Email, "invalid-guid") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetEmailId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }

        [Fact]
        public void GetEmailId_ReturnsEmptyGuid_WhenEmailClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetEmailId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }
    }
}