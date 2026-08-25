using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Converza.Common;
using System;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    public class CsatController : ControllerBase
    {
        private readonly converzaContext _context;

        public CsatController(converzaContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ApiResponse<CsatResponseVM>> Submit(CsatSurveyVM model)
        {
            try
            {
                // Find conversation by UID
                var conversation = await _context.Conversations.IgnoreQueryFilters()
                    .Where(x => x.Conversationuid == model.ConversationUid)
                    .FirstOrDefaultAsync();

                if (conversation == null)
                    return new ApiResponse<CsatResponseVM>() { IsSuccess = false, Message = "Conversation not found." };

                // Check if already submitted
                var existing = await _context.CsatSurveys.IgnoreQueryFilters()
                    .Where(x => x.ConversationId == conversation.Conversationid)
                    .FirstOrDefaultAsync();

                if (existing != null)
                    return new ApiResponse<CsatResponseVM>() { IsSuccess = false, Message = "Survey already submitted for this conversation." };

                var survey = new CsatSurvey
                {
                    Organizationid = conversation.Organizationid,
                    ConversationId = conversation.Conversationid,
                    CustomerId = conversation.Customerid ?? 0,
                    Rating = Math.Clamp(model.Rating, 1, 5),
                    Comment = model.Comment,
                    SubmittedOn = DateTime.UtcNow
                };

                _context.CsatSurveys.Add(survey);
                await _context.SaveChangesAsync();

                return new ApiResponse<CsatResponseVM>()
                {
                    IsSuccess = true,
                    Message = "Thank you for your feedback!",
                    Result = new CsatResponseVM
                    {
                        Id = survey.Id,
                        ConversationId = survey.ConversationId,
                        Rating = survey.Rating,
                        Comment = survey.Comment,
                        SubmittedOn = survey.SubmittedOn
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<CsatResponseVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<ApiResponse<CsatResponseVM>> GetByConversation(long conversationId)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<CsatResponseVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var survey = await _context.CsatSurveys
                .Where(x => x.ConversationId == conversationId)
                .Select(x => new CsatResponseVM
                {
                    Id = x.Id,
                    ConversationId = x.ConversationId,
                    Rating = x.Rating,
                    Comment = x.Comment,
                    SubmittedOn = x.SubmittedOn
                })
                .FirstOrDefaultAsync();

            return new ApiResponse<CsatResponseVM>()
            {
                IsSuccess = survey != null,
                Message = survey != null ? ApiMessages.Success : ApiMessages.NoDataFound,
                Result = survey
            };
        }

        [Authorize]
        [HttpGet]
        public async Task<ApiResponse<CsatSummaryVM>> GetSummary()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<CsatSummaryVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var surveys = await _context.CsatSurveys.ToListAsync();

            if (!surveys.Any())
            {
                return new ApiResponse<CsatSummaryVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new CsatSummaryVM()
                };
            }

            var summary = new CsatSummaryVM
            {
                AverageRating = Math.Round(surveys.Average(x => x.Rating), 2),
                TotalResponses = surveys.Count,
                Rating1Count = surveys.Count(x => x.Rating == 1),
                Rating2Count = surveys.Count(x => x.Rating == 2),
                Rating3Count = surveys.Count(x => x.Rating == 3),
                Rating4Count = surveys.Count(x => x.Rating == 4),
                Rating5Count = surveys.Count(x => x.Rating == 5)
            };

            return new ApiResponse<CsatSummaryVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = summary };
        }
    }
}
