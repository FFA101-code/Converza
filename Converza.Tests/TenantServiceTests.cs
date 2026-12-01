using System.Security.Claims;
using DataAccessLayer.Services;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Converza.Tests
{
    public class TenantServiceTests
    {
        private static TenantService WithClaims(params Claim[] claims)
        {
            var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
            return new TenantService(new HttpContextAccessor { HttpContext = http });
        }

        [Fact]
        public void Reads_the_organization_from_the_OrganizationId_claim()
        {
            var service = WithClaims(new Claim("OrganizationId", "42"));

            Assert.Equal(42, service.GetTenantId());
        }

        [Fact]
        public void Returns_zero_when_there_is_no_request()
        {
            var service = new TenantService(new HttpContextAccessor());

            Assert.Equal(0, service.GetTenantId());
        }

        [Fact]
        public void Returns_zero_when_the_claim_is_missing()
        {
            var service = WithClaims(new Claim(ClaimTypes.Name, "agent@example.com"));

            Assert.Equal(0, service.GetTenantId());
        }

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("12.5")]
        public void Returns_zero_when_the_claim_is_not_a_number(string value)
        {
            var service = WithClaims(new Claim("OrganizationId", value));

            Assert.Equal(0, service.GetTenantId());
        }

        [Fact]
        public void An_explicit_tenant_overrides_the_claim()
        {
            var service = WithClaims(new Claim("OrganizationId", "1"));

            service.SetTenantId(7);

            Assert.Equal(7, service.GetTenantId());
        }
    }
}
