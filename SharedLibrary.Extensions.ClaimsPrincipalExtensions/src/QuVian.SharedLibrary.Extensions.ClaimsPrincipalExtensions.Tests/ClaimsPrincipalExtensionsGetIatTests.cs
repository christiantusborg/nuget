using System;
using System.Security.Claims;
using QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions;
using Xunit;

namespace QuVian.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetIatTests
    {
        [Fact]
        public void GetIat_ReturnsLong_WhenIatClaimIsValid()
        {
            // Arrange
            var validIat = 1710000000L; // Example valid Unix timestamp
            var claims = new[] { new Claim("iat", validIat.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetIat();

            // Assert
            Assert.Equal(validIat, result);
        }

        [Fact]
        public void GetIat_ReturnsZero_WhenIatClaimIsInvalid()
        {
            // Arrange
            var claims = new[] { new Claim("iat", "invalid-iat") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetIat();

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void GetIat_ReturnsZero_WhenIatClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetIat();

            // Assert
            Assert.Equal(0, result);
        }
    }
}