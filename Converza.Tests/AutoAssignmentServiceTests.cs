using System;
using System.Threading;
using System.Threading.Tasks;
using ChatModule.Common.ChatHub_Helpers;
using ChatModule.Hubs;
using ChatModule.Services;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Converza.Tests
{
    public class AutoAssignmentServiceTests
    {
        // ChatHub keeps live SignalR connections in static lists keyed by organization,
        // so every test uses its own organization id to stay independent.
        private static int _nextOrg = 1000;
        private readonly int _org = Interlocked.Increment(ref _nextOrg);
        private readonly DbContextOptions<converzaContext> _options = TestDb.NewOptions();

        private converzaContext Db() => TestDb.WithoutTenant(_options);

        private void Seed(Action<converzaContext> seed)
        {
            using var db = Db();
            seed(db);
            db.SaveChanges();
        }

        private void EnableAutoAssign(int maxChatsPerAgent = 0, int? org = null) =>
            Seed(db => db.AutoAssignmentConfigs.Add(new AutoAssignmentConfig
            {
                Organizationid = org ?? _org, IsEnabled = true, MaxChatsPerAgent = maxChatsPerAgent, AssignmentMode = "LeastBusy"
            }));

        /// <summary>An active agent; "online" means a browser or mobile SignalR connection id is stored.</summary>
        private static Usermaster Agent(long id, int org, bool online = true) => new Usermaster
        {
            Userid = id, Organizationid = org, Username = "agent" + id, Isactive = true,
            Userconnectionid = online ? "conn-" + id : null
        };

        private static Conversation Chat(long id, int org, long? agentId = null, bool resolved = false) => new Conversation
        {
            Conversationid = id, Organizationid = org, Agentid = agentId, IsResolved = resolved,
            Content = "chat " + id, Timestamp = DateTime.UtcNow
        };

        private async Task<long> AutoAssign(long conversationId, long? groupId = null, int? org = null)
        {
            using var db = Db();
            return await new AutoAssignmentService(db).TryAutoAssign(conversationId, org ?? _org, groupId);
        }

        private Conversation Load(long conversationId)
        {
            using var db = Db();
            return db.Conversations.Find(conversationId);
        }

        [Fact]
        public async Task Does_nothing_when_auto_assignment_is_not_configured()
        {
            Seed(db => { db.Usermasters.Add(Agent(1, _org)); db.Conversations.Add(Chat(100, _org)); });

            Assert.Equal(0, await AutoAssign(100));
            Assert.Null(Load(100).Agentid);
        }

        [Fact]
        public async Task Does_nothing_when_auto_assignment_is_disabled()
        {
            Seed(db =>
            {
                db.AutoAssignmentConfigs.Add(new AutoAssignmentConfig { Organizationid = _org, IsEnabled = false });
                db.Usermasters.Add(Agent(1, _org));
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(0, await AutoAssign(100));
        }

        [Fact]
        public async Task Assigns_the_new_chat_to_the_least_busy_online_agent()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usermasters.AddRange(Agent(1, _org), Agent(2, _org));
                db.Conversations.AddRange(Chat(10, _org, agentId: 1), Chat(11, _org, agentId: 1), Chat(12, _org, agentId: 2));
                db.Conversations.Add(Chat(100, _org));
            });

            long assigned = await AutoAssign(100);

            Assert.Equal(2, assigned);
            var chat = Load(100);
            Assert.Equal(2, chat.Agentid);
            Assert.Equal(1, chat.Status); // 1 = assigned
        }

        [Fact]
        public async Task Resolved_chats_do_not_count_towards_an_agents_load()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usermasters.AddRange(Agent(1, _org), Agent(2, _org));
                // Agent 1 has three chats, all resolved; agent 2 has one open chat.
                db.Conversations.AddRange(
                    Chat(10, _org, 1, resolved: true), Chat(11, _org, 1, resolved: true), Chat(12, _org, 1, resolved: true),
                    Chat(13, _org, 2));
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(1, await AutoAssign(100));
        }

        [Fact]
        public async Task Offline_agents_are_skipped()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usermasters.AddRange(Agent(1, _org, online: false), Agent(2, _org));
                db.Conversations.AddRange(Chat(10, _org, agentId: 2), Chat(11, _org, agentId: 2));
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(2, await AutoAssign(100));
        }

        [Fact]
        public async Task Returns_zero_when_nobody_is_online()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usermasters.AddRange(Agent(1, _org, online: false), Agent(2, _org, online: false));
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(0, await AutoAssign(100));
            Assert.Null(Load(100).Agentid);
        }

        [Fact]
        public async Task An_agent_connected_to_the_admin_hub_counts_as_online()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usermasters.Add(Agent(1, _org, online: false));
                db.Conversations.Add(Chat(100, _org));
            });
            ChatHub.GetSuperAdminConnections(_org).Add(new SuperAdminConnection
            {
                AdminId = 1, AdminConnectionId = "hub-conn", OrganizationId = _org
            });

            Assert.Equal(1, await AutoAssign(100));
        }

        [Fact]
        public async Task Agents_at_their_chat_limit_are_skipped()
        {
            EnableAutoAssign(maxChatsPerAgent: 2);
            Seed(db =>
            {
                db.Usermasters.AddRange(Agent(1, _org), Agent(2, _org));
                db.Conversations.AddRange(Chat(10, _org, 1), Chat(11, _org, 1));             // agent 1 is full
                db.Conversations.AddRange(Chat(12, _org, 2));                                  // agent 2 has room
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(2, await AutoAssign(100));
        }

        [Fact]
        public async Task Returns_zero_when_every_agent_is_at_the_limit()
        {
            EnableAutoAssign(maxChatsPerAgent: 1);
            Seed(db =>
            {
                db.Usermasters.AddRange(Agent(1, _org), Agent(2, _org));
                db.Conversations.AddRange(Chat(10, _org, 1), Chat(11, _org, 2));
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(0, await AutoAssign(100));
        }

        [Fact]
        public async Task A_chat_for_a_group_goes_only_to_agents_of_that_group()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usergroups.Add(new Usergroup { Usergroupid = 5, Organizationid = _org, Groupname = "Sales", AutoAssignEnabled = true });
                db.Usermasters.AddRange(Agent(1, _org), Agent(2, _org));
                db.Usergroupmappings.Add(new Usergroupmapping { Userid = 2, Usergroupid = 5 });
                // Agent 2 is busier, but agent 1 is not in the Sales group.
                db.Conversations.AddRange(Chat(10, _org, 2), Chat(11, _org, 2));
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(2, await AutoAssign(100, groupId: 5));
        }

        [Fact]
        public async Task A_group_with_auto_assignment_switched_off_is_left_alone()
        {
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usergroups.Add(new Usergroup { Usergroupid = 5, Organizationid = _org, Groupname = "Sales", AutoAssignEnabled = false });
                db.Usermasters.Add(Agent(1, _org));
                db.Usergroupmappings.Add(new Usergroupmapping { Userid = 1, Usergroupid = 5 });
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(0, await AutoAssign(100, groupId: 5));
        }

        [Fact]
        public async Task Never_assigns_a_chat_to_an_agent_of_another_organization()
        {
            // The chat widget and webhooks run without a logged-in user, so the tenant query
            // filter is off. Auto-assignment must still stay inside the chat's own organization.
            int otherOrg = Interlocked.Increment(ref _nextOrg);
            EnableAutoAssign();
            Seed(db =>
            {
                db.Usermasters.Add(Agent(1, _org));
                db.Conversations.AddRange(Chat(10, _org, 1), Chat(11, _org, 1)); // our agent is busy
                db.Usermasters.Add(Agent(2, otherOrg));                         // idle agent of another company
                db.Conversations.Add(Chat(100, _org));
            });

            Assert.Equal(1, await AutoAssign(100));
        }
    }
}
