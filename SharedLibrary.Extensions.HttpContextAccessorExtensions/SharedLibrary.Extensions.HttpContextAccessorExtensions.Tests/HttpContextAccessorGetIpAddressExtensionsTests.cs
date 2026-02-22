using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Moq;

namespace QuVian.SharedLibrary.Extensions.HttpContextAccessorExtensions.Tests;

public class HttpContextAccessorGetIpAddressExtensionsTests
{
    [Fact]
    public void GetIpAddress_Returns_XForwardedFor_When_Header_Is_Present()
    {
        // Arrange
        var httpContextAccessor = CreateHttpContextAccessor(new Dictionary<string, StringValues>
        {
            { "X-Forwarded-For", "203.0.113.1, 198.51.100.2" }
        });

        // Act
        var ipAddress = httpContextAccessor.GetIpAddress();

        // Assert
        Assert.Equal("203.0.113.1", ipAddress);
    }

    [Fact]
    public void GetIpAddress_Returns_XRealIp_When_Header_Is_Present()
    {
        // Arrange
        var httpContextAccessor = CreateHttpContextAccessor(new Dictionary<string, StringValues>
        {
            { "X-Real-IP", "192.0.2.100" }
        });

        // Act
        var ipAddress = httpContextAccessor.GetIpAddress();

        // Assert
        Assert.Equal("192.0.2.100", ipAddress);
    }

    [Fact]
    public void GetIpAddress_Returns_RemoteIpAddress_When_No_Headers()
    {
        // Arrange
        var ip = IPAddress.Parse("203.0.113.45");
        var httpContextAccessor = CreateHttpContextAccessor(new Dictionary<string, StringValues>(), ip);

        // Act
        var ipAddress = httpContextAccessor.GetIpAddress();

        // Assert
        Assert.Equal("203.0.113.45", ipAddress);
    }

    [Fact]
    public void GetIpAddress_Returns_MappedIPv4_When_IPv6Mapped()
    {
        // Arrange
        var ip = IPAddress.Parse("::ffff:203.0.113.45"); // IPv6-mapped IPv4
        var httpContextAccessor = CreateHttpContextAccessor(new Dictionary<string, StringValues>(), ip);

        // Act
        var ipAddress = httpContextAccessor.GetIpAddress();

        // Assert
        Assert.Equal("203.0.113.45", ipAddress);
    }

    [Fact]
    public void GetIpAddress_Returns_Default_When_No_HttpContext()
    {
        // Arrange
        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.Setup(x => x.HttpContext).Returns((HttpContext)null);

        // Act
        var ipAddress = httpContextAccessor.Object.GetIpAddress();

        // Assert
        Assert.Equal("IP_address_not_available", ipAddress);
    }

    private static IHttpContextAccessor CreateHttpContextAccessor(
        Dictionary<string, StringValues> headers,
        IPAddress remoteIp = null)
    {
        var context = new DefaultHttpContext();
        var accessor = new Mock<IHttpContextAccessor>();

        foreach (var header in headers)
        {
            context.Request.Headers[header.Key] = header.Value;
        }

        if (remoteIp != null)
        {
            context.Connection.RemoteIpAddress = remoteIp;
        }

        accessor.Setup(x => x.HttpContext).Returns(context);

        return accessor.Object;
    }
}