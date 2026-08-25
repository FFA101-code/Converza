using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly converzaContext _context;

        public AnalyticsController(converzaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ApiResponse<DashboardSummaryVM>> GetDashboardSummary()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<DashboardSummaryVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");
                var now = DateTime.UtcNow;
                var thirtyDaysAgo = now.AddDays(-30);

                var conversations = _context.Conversations.AsQueryable();

                int total = await conversations.CountAsync();
                int active = await conversations.Where(x => x.IsResolved == false || x.IsResolved == null).CountAsync();
                int resolved = await conversations.Where(x => x.IsResolved == true).CountAsync();
                int unassigned = await conversations.Where(x => (x.Agentid == null || x.Agentid == 0) && (x.IsResolved == false || x.IsResolved == null)).CountAsync();
                int totalCustomers = await _context.Customers.CountAsync();
                int totalAgents = await _context.Usermasters.Where(x => x.Isactive == true).CountAsync();

                double avgCsat = 0;
                var csatData = await _context.CsatSurveys.ToListAsync();
                if (csatData.Any())
                    avgCsat = Math.Round(csatData.Average(x => x.Rating), 1);

                // Last 30 days trend
                var recentConversations = await conversations
                    .Where(x => x.Timestamp >= thirtyDaysAgo)
                    .Select(x => new { x.Timestamp, x.IsResolved })
                    .ToListAsync();

                var trend = new List<ConversationTrendVM>();
                for (int i = 29; i >= 0; i--)
                {
                    var date = now.AddDays(-i).Date;
                    var dayConvos = recentConversations.Where(x => x.Timestamp.Date == date);
                    trend.Add(new ConversationTrendVM
                    {
                        Date = date.ToString("yyyy-MM-dd"),
                        NewConversations = dayConvos.Count(),
                        ResolvedConversations = dayConvos.Count(x => x.IsResolved == true)
                    });
                }

                // Channel breakdown
                var channels = await conversations
                    .GroupBy(x => x.Source ?? "widget")
                    .Select(g => new { Channel = g.Key, Count = g.Count() })
                    .ToListAsync();

                var channelBreakdown = channels.Select(c => new ChannelReportVM
                {
                    Channel = c.Channel,
                    Count = c.Count,
                    Percentage = total > 0 ? Math.Round((double)c.Count / total * 100, 1) : 0
                }).ToList();

                return new ApiResponse<DashboardSummaryVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new DashboardSummaryVM
                    {
                        TotalConversations = total,
                        ActiveConversations = active,
                        ResolvedConversations = resolved,
                        UnassignedConversations = unassigned,
                        TotalCustomers = totalCustomers,
                        TotalAgents = totalAgents,
                        AvgCsat = avgCsat,
                        AvgResolutionMinutes = 0,
                        Last30DaysTrend = trend,
                        ChannelBreakdown = channelBreakdown
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<DashboardSummaryVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<AgentPerformanceVM>>> GetAgentPerformance()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<AgentPerformanceVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var agents = await _context.Usermasters
                    .Where(x => x.Isactive == true)
                    .Select(x => new { x.Userid, Name = x.Firstname + " " + x.Lastname })
                    .ToListAsync();

                var result = new List<AgentPerformanceVM>();

                foreach (var agent in agents)
                {
                    var agentConvos = await _context.Conversations
                        .Where(x => x.Agentid == agent.Userid)
                        .ToListAsync();

                    int totalConvos = agentConvos.Count;
                    int resolvedConvos = agentConvos.Count(x => x.IsResolved == true);
                    int activeConvos = agentConvos.Count(x => x.IsResolved == false || x.IsResolved == null);

                    // CSAT for this agent
                    var agentConvoIds = agentConvos.Select(x => x.Conversationid).ToList();
                    var agentCsat = await _context.CsatSurveys
                        .Where(x => agentConvoIds.Contains(x.ConversationId))
                        .ToListAsync();

                    double csatAvg = agentCsat.Any() ? Math.Round(agentCsat.Average(x => x.Rating), 1) : 0;

                    // Calculate avg first response time
                    double avgFirstResponse = 0;
                    if (agentConvos.Any())
                    {
                        var responseTimes = new List<double>();
                        foreach (var convo in agentConvos.Take(100))
                        {
                            var firstReply = await _context.Conversationdetails
                                .Where(x => x.Conversationid == convo.Conversationid.ToString()
                                    && x.Fromuserid == agent.Userid
                                    && (x.Sendtocustomer == true || x.Sendtocustomer == null))
                                .OrderBy(x => x.Timestamp)
                                .FirstOrDefaultAsync();

                            if (firstReply != null)
                            {
                                var diff = (firstReply.Timestamp - convo.Timestamp).TotalMinutes;
                                if (diff > 0 && diff < 1440)
                                    responseTimes.Add(diff);
                            }
                        }
                        if (responseTimes.Any())
                            avgFirstResponse = Math.Round(responseTimes.Average(), 1);
                    }

                    result.Add(new AgentPerformanceVM
                    {
                        AgentId = agent.Userid,
                        AgentName = agent.Name,
                        TotalConversations = totalConvos,
                        ResolvedConversations = resolvedConvos,
                        ActiveConversations = activeConvos,
                        AvgFirstResponseMinutes = avgFirstResponse,
                        AvgResolutionMinutes = 0,
                        CsatAverage = csatAvg,
                        CsatCount = agentCsat.Count
                    });
                }

                return new ApiResponse<List<AgentPerformanceVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result.OrderByDescending(x => x.TotalConversations).ToList()
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<AgentPerformanceVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<ConversationTrendVM>>> GetConversationTrends(int days = 30)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<ConversationTrendVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                if (days > 90) days = 90;
                var startDate = DateTime.UtcNow.AddDays(-days);

                var conversations = await _context.Conversations
                    .Where(x => x.Timestamp >= startDate)
                    .Select(x => new { x.Timestamp, x.IsResolved })
                    .ToListAsync();

                var trend = new List<ConversationTrendVM>();
                for (int i = days - 1; i >= 0; i--)
                {
                    var date = DateTime.UtcNow.AddDays(-i).Date;
                    var dayConvos = conversations.Where(x => x.Timestamp.Date == date);
                    trend.Add(new ConversationTrendVM
                    {
                        Date = date.ToString("yyyy-MM-dd"),
                        NewConversations = dayConvos.Count(),
                        ResolvedConversations = dayConvos.Count(x => x.IsResolved == true)
                    });
                }

                return new ApiResponse<List<ConversationTrendVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = trend
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<ConversationTrendVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<TagReportVM>>> GetTagReport()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<TagReportVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var tags = await _context.ConversationTags.ToListAsync();
                var mappings = await _context.ConversationTagMappings.ToListAsync();

                var result = tags.Select(t => new TagReportVM
                {
                    TagId = t.Id,
                    TagName = t.Name,
                    TagColor = t.Color,
                    Count = mappings.Count(m => m.TagId == t.Id)
                }).OrderByDescending(x => x.Count).ToList();

                return new ApiResponse<List<TagReportVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<TagReportVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<ChannelReportVM>>> GetChannelReport()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<ChannelReportVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var conversations = await _context.Conversations
                    .GroupBy(x => x.Source ?? "widget")
                    .Select(g => new { Channel = g.Key, Count = g.Count() })
                    .ToListAsync();

                int total = conversations.Sum(x => x.Count);

                var result = conversations.Select(c => new ChannelReportVM
                {
                    Channel = c.Channel,
                    Count = c.Count,
                    Percentage = total > 0 ? Math.Round((double)c.Count / total * 100, 1) : 0
                }).OrderByDescending(x => x.Count).ToList();

                return new ApiResponse<List<ChannelReportVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<ChannelReportVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<HourlyVolumeVM>>> GetPeakHours()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<HourlyVolumeVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var last30Days = DateTime.UtcNow.AddDays(-30);
                var conversations = await _context.Conversations
                    .Where(x => x.Timestamp >= last30Days)
                    .Select(x => x.Timestamp.Hour)
                    .ToListAsync();

                var result = Enumerable.Range(0, 24).Select(h => new HourlyVolumeVM
                {
                    Hour = h,
                    Count = conversations.Count(x => x == h)
                }).ToList();

                return new ApiResponse<List<HourlyVolumeVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<HourlyVolumeVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }
    }
}
