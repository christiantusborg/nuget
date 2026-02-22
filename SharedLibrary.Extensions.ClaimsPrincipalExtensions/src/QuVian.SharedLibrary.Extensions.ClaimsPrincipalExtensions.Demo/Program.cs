// QuVian.Extensions.Demo Console Application

using System.Security.Claims;

namespace QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions.Demo
{
    class Program
    {
        static void Main()
        {
            var userId = Guid.NewGuid();
            var employeeId = Guid.NewGuid();
            var organizationId = Guid.NewGuid();
            var sessionId = Guid.NewGuid();
            var emailId = Guid.NewGuid();
            var iat = 1710000000L; // Example Unix timestamp
            var refreshTokenVerifier = "sample_refresh_token";

            var claims = new[]
            {
                new Claim("userId", userId.ToString()),
                new Claim("employeeId", employeeId.ToString()),
                new Claim("OrganizationId", organizationId.ToString()),
                new Claim("SessionId", sessionId.ToString()),
                new Claim(ClaimTypes.Email, emailId.ToString()),
                new Claim("iat", iat.ToString()),
                new Claim("RefreshTokenVerifier", refreshTokenVerifier)
            };

            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            Console.WriteLine("ClaimsPrincipal Extensions Demo\n");
            Console.WriteLine($"UserId: {principal.GetUserId()}");
            Console.WriteLine($"EmployeeId: {principal.GetEmployeeId()}");
            Console.WriteLine($"OrganizationId: {principal.GetOrganizationId()}");
            Console.WriteLine($"SessionId: {principal.GetSessionId()}");
            Console.WriteLine($"EmailId: {principal.GetEmailId()}");
            Console.WriteLine($"IAT: {principal.GetIat()}");
            Console.WriteLine($"RefreshTokenVerifier: {principal.GetRefreshTokenVerifier()}");
        }
    }
}