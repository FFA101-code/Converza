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
    public class ConversationTagController : ControllerBase
    {
        private readonly converzaContext _context;

        public ConversationTagController(converzaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ApiResponse<List<ConversationTagVM>>> GetAll()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<ConversationTagVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var data = await _context.ConversationTags
                .Select(x => new ConversationTagVM { Id = x.Id, Name = x.Name, Color = x.Color })
                .ToListAsync();

            return new ApiResponse<List<ConversationTagVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = data };
        }

        [HttpPost]
        public async Task<ApiResponse<ConversationTagVM>> Save(ConversationTagVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                if (model.Id > 0)
                {
                    var existing = await _context.ConversationTags.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                    if (existing == null)
                        return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                    existing.Name = model.Name;
                    existing.Color = model.Color;
                    _context.ConversationTags.Update(existing);
                }
                else
                {
                    _context.ConversationTags.Add(new ConversationTag { Name = model.Name, Color = model.Color ?? "#1976d2" });
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<ConversationTagVM>() { IsSuccess = true, Message = ApiMessages.Success };
            }
            catch (Exception)
            {
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpDelete]
        public async Task<ApiResponse<ConversationTagVM>> Delete(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var tag = await _context.ConversationTags.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (tag == null)
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

            // Remove all mappings for this tag
            var mappings = await _context.ConversationTagMappings.Where(x => x.TagId == id).ToListAsync();
            _context.ConversationTagMappings.RemoveRange(mappings);
            _context.ConversationTags.Remove(tag);
            await _context.SaveChangesAsync();

            return new ApiResponse<ConversationTagVM>() { IsSuccess = true, Message = ApiMessages.Success };
        }

        [HttpPost]
        public async Task<ApiResponse<ConversationTagVM>> Assign(AssignTagVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            // Check if already assigned
            var existing = await _context.ConversationTagMappings
                .Where(x => x.ConversationId == model.ConversationId && x.TagId == model.TagId)
                .FirstOrDefaultAsync();

            if (existing != null)
                return new ApiResponse<ConversationTagVM>() { IsSuccess = true, Message = "Tag already assigned." };

            long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");

            _context.ConversationTagMappings.Add(new ConversationTagMapping
            {
                ConversationId = model.ConversationId,
                TagId = model.TagId,
                AddedBy = userId,
                AddedOn = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return new ApiResponse<ConversationTagVM>() { IsSuccess = true, Message = ApiMessages.Success };
        }

        [HttpDelete]
        public async Task<ApiResponse<ConversationTagVM>> Remove(long conversationId, long tagId)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var mapping = await _context.ConversationTagMappings
                .Where(x => x.ConversationId == conversationId && x.TagId == tagId)
                .FirstOrDefaultAsync();

            if (mapping == null)
                return new ApiResponse<ConversationTagVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

            _context.ConversationTagMappings.Remove(mapping);
            await _context.SaveChangesAsync();

            return new ApiResponse<ConversationTagVM>() { IsSuccess = true, Message = ApiMessages.Success };
        }

        [HttpGet]
        public async Task<ApiResponse<List<ConversationTagVM>>> GetByConversation(long conversationId)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<ConversationTagVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var tags = await (from m in _context.ConversationTagMappings
                             join t in _context.ConversationTags on m.TagId equals t.Id
                             where m.ConversationId == conversationId
                             select new ConversationTagVM { Id = t.Id, Name = t.Name, Color = t.Color })
                            .ToListAsync();

            return new ApiResponse<List<ConversationTagVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = tags };
        }
    }
}
