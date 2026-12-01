using System;
using DataAccessLayer.Models;
using DataAccessLayer.Services;
using Microsoft.EntityFrameworkCore;

namespace Converza.Tests
{
    /// <summary>Creates an isolated in-memory database per test.</summary>
    internal static class TestDb
    {
        public static DbContextOptions<converzaContext> NewOptions() =>
            new DbContextOptionsBuilder<converzaContext>()
                .UseInMemoryDatabase("converza-tests-" + Guid.NewGuid())
                .Options;

        /// <summary>A context whose tenant is fixed, as in an authenticated API request.</summary>
        public static converzaContext ForTenant(DbContextOptions<converzaContext> options, int organizationId)
        {
            var tenant = new TenantService(new Microsoft.AspNetCore.Http.HttpContextAccessor());
            tenant.SetTenantId(organizationId);
            return new converzaContext(options, tenant);
        }

        /// <summary>A context with no tenant: background work such as webhooks and the chat widget.</summary>
        public static converzaContext WithoutTenant(DbContextOptions<converzaContext> options) =>
            new converzaContext(options, new TenantService(new Microsoft.AspNetCore.Http.HttpContextAccessor()));
    }
}
