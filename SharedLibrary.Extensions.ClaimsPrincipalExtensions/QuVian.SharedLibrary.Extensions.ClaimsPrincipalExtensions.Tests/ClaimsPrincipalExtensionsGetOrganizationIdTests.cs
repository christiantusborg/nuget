using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetOrganizationIdTests
    {
        [Fact]
        public void GetOrganizationId_ReturnsGuid_WhenOrganizationIdClaimIsValid()
        {
            // Arrange
            var validGuid = Guid.NewGuid();
            var claims = new[] { new Claim("OrganizationId", validGuid.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetOrganizationId();

            // Assert
            Assert.Equal(validGuid, result);
        }

        [Fact]
        public void GetOrganizationId_ReturnsEmptyGuid_WhenOrganizationIdClaimIsInvalid()
        {
            // Arrange
            var claims = new[] { new Claim("OrganizationId", "invalid-guid") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetOrganizationId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }

        [Fact]
        public void GetOrganizationId_ReturnsEmptyGuid_WhenOrganizationIdClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetOrganizationId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }
    }
}