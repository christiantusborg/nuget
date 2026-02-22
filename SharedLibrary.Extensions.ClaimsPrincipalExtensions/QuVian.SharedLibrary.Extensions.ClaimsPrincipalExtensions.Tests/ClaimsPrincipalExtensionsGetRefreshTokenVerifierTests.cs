using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetRefreshTokenVerifierTests
    {
        [Fact]
        public void GetRefreshTokenVerifier_ReturnsValue_WhenClaimIsPresent()
        {
            // Arrange
            var expectedValue = "valid_refresh_token_verifier";
            var claims = new[] { new Claim("RefreshTokenVerifier", expectedValue) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetRefreshTokenVerifier();

            // Assert
            Assert.Equal(expectedValue, result);
        }

        [Fact]
        public void GetRefreshTokenVerifier_ReturnsEmptyString_WhenClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetRefreshTokenVerifier();

            // Assert
            Assert.Equal(string.Empty, result);
        }
    }
}