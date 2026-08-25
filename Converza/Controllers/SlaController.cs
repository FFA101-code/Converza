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
    public class SlaController : ControllerBase
    {
        private readonly converzaContext _context;

        public SlaController(converzaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ApiResponse<List<SlaPolicyVM>>> GetPolicies()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<SlaPolicyVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var policies = await _context.SlaPolicies.OrderByDescending(x => x.CreatedOn).ToListAsync();
                var agents = await _context.Usermasters.Select(x => new { x.Userid, Name = x.Firstname + " " + x.Lastname }).ToListAsync();
                var groups = await _context.Usergroups.Select(x => new { x.Usergroupid, x.Groupname }).ToListAsync();

                var result = policies.Select(p => new SlaPolicyVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    FirstResponseMinutes = p.FirstResponseMinutes,
                    ResolutionMinutes = p.ResolutionMinutes,
                    EscalateOnBreach = p.EscalateOnBreach,
                    EscalateToAgentId = p.EscalateToAgentId,
                    EscalateToAgentName = p.EscalateToAgentId.HasValue ? agents.FirstOrDefault(a => a.Userid == p.EscalateToAgentId)?.Name : null,
                    EscalateToGroupId = p.EscalateToGroupId,
                    EscalateToGroupName = p.EscalateToGroupId.HasValue ? groups.FirstOrDefault(g => g.Usergroupid == p.EscalateToGroupId)?.Groupname : null,
                    IsActive = p.IsActive
                }).ToList();

                return new ApiResponse<List<SlaPolicyVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<SlaPolicyVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpPost]
        public async Task<ApiResponse<SlaPolicyVM>> SavePolicy(SlaPolicyVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<SlaPolicyVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");

                if (model.Id > 0)
                {
                    var existing = await _context.SlaPolicies.FindAsync(model.Id);
                    if (existing == null)
                        return new ApiResponse<SlaPolicyVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                    existing.Name = model.Name;
                    existing.FirstResponseMinutes = model.FirstResponseMinutes;
                    existing.ResolutionMinutes = model.ResolutionMinutes;
                    existing.EscalateOnBreach = model.EscalateOnBreach;
                    existing.EscalateToAgentId = model.EscalateToAgentId;
                    existing.EscalateToGroupId = model.EscalateToGroupId;
                    existing.IsActive = model.IsActive;
                    _context.SlaPolicies.Update(existing);
                }
                else
                {
                    _context.SlaPolicies.Add(new SlaPolicy
                    {
                        Name = model.Name,
                        FirstResponseMinutes = model.FirstResponseMinutes,
                        ResolutionMinutes = model.ResolutionMinutes,
                        EscalateOnBreach = model.EscalateOnBreach,
                        EscalateToAgentId = model.EscalateToAgentId,
                        EscalateToGroupId = model.EscalateToGroupId,
                        IsActive = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.UtcNow
                    });
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<SlaPolicyVM>() { IsSuccess = true, Message = ApiMessages.Success };
            }
            catch (Exception)
            {
                return new ApiResponse<SlaPolicyVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpDelete]
        public async Task<ApiResponse<string>> DeletePolicy(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var policy = await _context.SlaPolicies.FindAsync(id);
                if (policy == null)
                    return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                _context.SlaPolicies.Remove(policy);
                await _context.SaveChangesAsync();

                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = "ok" };
            }
            catch (Exception)
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<SlaBreachLogVM>>> GetBreaches(int pageNo = 1, int pageSize = 50)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<SlaBreachLogVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var breaches = await _context.SlaBreachLogs
                    .OrderByDescending(x => x.BreachedOn)
                    .Skip((pageNo - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var policies = await _context.SlaPolicies.ToListAsync();
                var conversations = await _context.Conversations
                    .Where(x => breaches.Select(b => b.ConversationId).Contains(x.Conversationid))
                    .ToListAsync();
                var agents = await _context.Usermasters.Select(x => new { x.Userid, Name = x.Firstname + " " + x.Lastname }).ToListAsync();

                var result = breaches.Select(b => new SlaBreachLogVM
                {
                    Id = b.Id,
                    ConversationId = b.ConversationId,
                    ConversationUid = conversations.FirstOrDefault(c => c.Conversationid == b.ConversationId)?.Conversationuid,
                    PolicyName = policies.FirstOrDefault(p => p.Id == b.SlaPolicyId)?.Name,
                    BreachType = b.BreachType,
                    BreachedOn = b.BreachedOn,
                    IsEscalated = b.IsEscalated,
                    EscalatedToAgentName = b.EscalatedToAgentId.HasValue ? agents.FirstOrDefault(a => a.Userid == b.EscalatedToAgentId)?.Name : null
                }).ToList();

                return new ApiResponse<List<SlaBreachLogVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<SlaBreachLogVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<SlaSummaryVM>> GetSummary()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<SlaSummaryVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int totalConversations = await _context.Conversations.CountAsync();
                int breachedCount = await _context.SlaBreachLogs.Select(x => x.ConversationId).Distinct().CountAsync();
                int withinSla = totalConversations - breachedCount;
                double compliance = totalConversations > 0 ? Math.Round((double)withinSla / totalConversations * 100, 1) : 100;

                return new ApiResponse<SlaSummaryVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new SlaSummaryVM
                    {
                        TotalConversations = totalConversations,
                        WithinSla = withinSla,
                        Breached = breachedCount,
                        CompliancePercentage = compliance,
                        AvgFirstResponseMinutes = 0,
                        AvgResolutionMinutes = 0
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<SlaSummaryVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }
    }
}
