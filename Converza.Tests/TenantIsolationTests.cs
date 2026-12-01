using System;
using System.Linq;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Converza.Tests
{
    /// <summary>
    /// Multi-tenancy is enforced by EF Core global query filters on Organizationid.
    /// These tests make sure one organization can never read another organization's data.
    /// </summary>
    public class TenantIsolationTests
    {
        private static DbContextOptions<converzaContext> SeedTwoOrganizations()
        {
            var options = TestDb.NewOptions();
            using var db = TestDb.WithoutTenant(options);
            db.Conversations.AddRange(
                new Conversation { Conversationid = 1, Organizationid = 1, Content = "Hello from org 1", Timestamp = DateTime.UtcNow },
                new Conversation { Conversationid = 2, Organizationid = 1, Content = "Second chat of org 1", Timestamp = DateTime.UtcNow },
                new Conversation { Conversationid = 3, Organizationid = 2, Content = "Hello from org 2", Timestamp = DateTime.UtcNow });
            db.Customers.AddRange(
                new Customer { Id = 1, Organizationid = 1, Fullname = "Anna" },
                new Customer { Id = 2, Organizationid = 2, Fullname = "Ben" });
            db.Usermasters.AddRange(
                new Usermaster { Userid = 1, Organizationid = 1, Username = "agent.one", Isactive = true },
                new Usermaster { Userid = 2, Organizationid = 2, Username = "agent.two", Isactive = true });
            db.SaveChanges();
            return options;
        }

        [Fact]
        public void A_tenant_sees_only_its_own_conversations()
        {
            var options = SeedTwoOrganizations();
            using var db = TestDb.ForTenant(options, organizationId: 1);

            var ids = db.Conversations.Select(c => c.Conversationid).OrderBy(id => id).ToList();

            Assert.Equal(new long[] { 1, 2 }, ids);
        }

        [Fact]
        public void A_tenant_cannot_load_another_tenants_conversation_by_id()
        {
            var options = SeedTwoOrganizations();
            using var db = TestDb.ForTenant(options, organizationId: 1);

            var foreign = db.Conversations.FirstOrDefault(c => c.Conversationid == 3);

            Assert.Null(foreign);
        }

        [Fact]
        public void Customers_and_agents_are_isolated_too()
        {
            var options = SeedTwoOrganizations();
            using var db = TestDb.ForTenant(options, organizationId: 2);

            Assert.Equal(new[] { "Ben" }, db.Customers.Select(c => c.Fullname).ToArray());
            Assert.Equal(new[] { "agent.two" }, db.Usermasters.Select(u => u.Username).ToArray());
        }

        [Fact]
        public void Without_a_tenant_the_filter_is_off_for_background_work()
        {
            var options = SeedTwoOrganizations();
            using var db = TestDb.WithoutTenant(options);

            Assert.Equal(3, db.Conversations.Count());
        }

        [Fact]
        public void IgnoreQueryFilters_gives_platform_level_access()
        {
            var options = SeedTwoOrganizations();
            using var db = TestDb.ForTenant(options, organizationId: 1);

            Assert.Equal(3, db.Conversations.IgnoreQueryFilters().Count());
        }
    }
}
