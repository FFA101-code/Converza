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
    [Authorize]
    public class OnboardingController : ControllerBase
    {
        private readonly converzaContext _context;

        public OnboardingController(converzaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ApiResponse<OnboardingStatusVM>> GetStatus()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<OnboardingStatusVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

            var status = await _context.OnboardingStatuses
                .Where(x => x.Organizationid == orgId)
                .FirstOrDefaultAsync();

            if (status == null)
            {
                return new ApiResponse<OnboardingStatusVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new OnboardingStatusVM { IsOnboardingComplete = true }
                };
            }

            var result = new OnboardingStatusVM
            {
                HasCustomizedWidget = status.HasCustomizedWidget,
                HasConnectedChannel = status.HasConnectedChannel,
                HasInvitedAgent = status.HasInvitedAgent,
                HasCreatedGroup = status.HasCreatedGroup,
                HasSetBusinessHours = status.HasSetBusinessHours,
                IsOnboardingComplete = status.IsOnboardingComplete,
                CreatedOn = status.CreatedOn,
                CompletedOn = status.CompletedOn
            };

            return new ApiResponse<OnboardingStatusVM>() { IsSuccess = true, Message = ApiMessages.Success, Result = result };
        }

        [HttpPut]
        public async Task<ApiResponse<OnboardingStatusVM>> Complete()
        {
            if (!TokenValidator.IsValidToken(Request))
            {
                return new ApiResponse<OnboardingStatusVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };
            }

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

            var status = await _context.OnboardingStatuses
                .Where(x => x.Organizationid == orgId)
                .FirstOrDefaultAsync();

            if (status == null)
            {
                return new ApiResponse<OnboardingStatusVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };
            }

            status.IsOnboardingComplete = true;
            status.CompletedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ApiResponse<OnboardingStatusVM>() { IsSuccess = true, Message = ApiMessages.Success };
        }
    }
}
