using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Moq;

namespace QuVian.SharedLibrary.Extensions.HttpContextAccessorExtensions.Tests;

public class HttpContextAccessorGetUserAgentExtensionsTests
{
    [Fact]
    public void GetUserAgent_Returns_UserAgent_When_Header_Is_Present()
    {
        // Arrange
        var expectedUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
        var httpContextAccessor = CreateHttpContextAccessor(new Dictionary<string, StringValues>
        {
            { "User-Agent", expectedUserAgent }
        });

        // Act
        var userAgent = httpContextAccessor.GetUserAgent();

        // Assert
        Assert.Equal(expectedUserAgent, userAgent);
    }

    [Fact]
    public void GetUserAgent_Returns_Default_When_Header_Is_Missing()
    {
        // Arrange
        var httpContextAccessor = CreateHttpContextAccessor(new Dictionary<string, StringValues>());

        // Act
        var userAgent = httpContextAccessor.GetUserAgent();

        // Assert
        Assert.Equal("No-User-Agent", userAgent);
    }

    private static IHttpContextAccessor CreateHttpContextAccessor(Dictionary<string, StringValues> headers)
    {
        var context = new DefaultHttpContext();
        var accessor = new Mock<IHttpContextAccessor>();

        foreach (var header in headers)
        {
            context.Request.Headers[header.Key] = header.Value;
        }

        accessor.Setup(x => x.HttpContext).Returns(context);

        return accessor.Object;
    }
}