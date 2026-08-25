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
    public class TransferController : ControllerBase
    {
        private readonly converzaContext _context;

        public TransferController(converzaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ApiResponse<string>> TransferConversation(ConversationTransferVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                long fromAgentId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");

                var conversation = await _context.Conversations
                    .Where(x => x.Conversationid == model.ConversationId)
                    .FirstOrDefaultAsync();

                if (conversation == null)
                    return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                // Log the transfer
                _context.ConversationTransfers.Add(new ConversationTransfer
                {
                    ConversationId = model.ConversationId,
                    FromAgentId = fromAgentId,
                    ToAgentId = model.ToAgentId,
                    ToGroupId = model.ToGroupId,
                    Note = model.Note,
                    TransferredOn = DateTime.UtcNow
                });

                // Update conversation assignment
                conversation.Agentid = model.ToAgentId;
                if (model.ToGroupId.HasValue && model.ToGroupId > 0)
                    conversation.Groupid = model.ToGroupId;

                _context.Conversations.Update(conversation);
                await _context.SaveChangesAsync();

                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = "ok" };
            }
            catch (Exception)
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<TransferHistoryVM>>> GetHistory(long conversationId)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<TransferHistoryVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var transfers = await _context.ConversationTransfers
                    .Where(x => x.ConversationId == conversationId)
                    .OrderByDescending(x => x.TransferredOn)
                    .ToListAsync();

                var agents = await _context.Usermasters
                    .Select(x => new { x.Userid, Name = x.Firstname + " " + x.Lastname })
                    .ToListAsync();

                var groups = await _context.Usergroups
                    .Select(x => new { x.Usergroupid, x.Groupname })
                    .ToListAsync();

                var result = transfers.Select(t => new TransferHistoryVM
                {
                    Id = t.Id,
                    ConversationId = t.ConversationId,
                    FromAgentName = agents.FirstOrDefault(a => a.Userid == t.FromAgentId)?.Name,
                    ToAgentName = agents.FirstOrDefault(a => a.Userid == t.ToAgentId)?.Name,
                    ToGroupName = t.ToGroupId.HasValue ? groups.FirstOrDefault(g => g.Usergroupid == t.ToGroupId)?.Groupname : null,
                    Note = t.Note,
                    TransferredOn = t.TransferredOn
                }).ToList();

                return new ApiResponse<List<TransferHistoryVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<TransferHistoryVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }
    }
}
