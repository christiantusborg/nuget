using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Tests
{
    public class ClaimsPrincipalExtensionsGetEmployeeIdTests
    {
        [Fact]
        public void GetEmployeeId_ReturnsGuid_WhenEmployeeIdClaimIsValid()
        {
            // Arrange
            var validGuid = Guid.NewGuid();
            var claims = new[] { new Claim("employeeId", validGuid.ToString()) };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetEmployeeId();

            // Assert
            Assert.Equal(validGuid, result);
        }

        [Fact]
        public void GetEmployeeId_ReturnsEmptyGuid_WhenEmployeeIdClaimIsInvalid()
        {
            // Arrange
            var claims = new[] { new Claim("employeeId", "invalid-guid") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            // Act
            var result = principal.GetEmployeeId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }

        [Fact]
        public void GetEmployeeId_ReturnsEmptyGuid_WhenEmployeeIdClaimIsMissing()
        {
            // Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity());

            // Act
            var result = principal.GetEmployeeId();

            // Assert
            Assert.Equal(Guid.Empty, result);
        }
    }
}