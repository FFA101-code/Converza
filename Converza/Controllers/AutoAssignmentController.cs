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
    public class AutoAssignmentController : ControllerBase
    {
        private readonly converzaContext _context;

        public AutoAssignmentController(converzaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ApiResponse<AutoAssignmentConfigVM>> GetConfig()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<AutoAssignmentConfigVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

            var config = await _context.AutoAssignmentConfigs
                .Where(x => x.Organizationid == orgId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                return new ApiResponse<AutoAssignmentConfigVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new AutoAssignmentConfigVM { IsEnabled = false, MaxChatsPerAgent = 0, AssignmentMode = "least-busy" }
                };
            }

            return new ApiResponse<AutoAssignmentConfigVM>()
            {
                IsSuccess = true,
                Message = ApiMessages.Success,
                Result = new AutoAssignmentConfigVM
                {
                    Id = config.Id,
                    IsEnabled = config.IsEnabled,
                    MaxChatsPerAgent = config.MaxChatsPerAgent,
                    AssignmentMode = config.AssignmentMode
                }
            };
        }

        [HttpPost]
        public async Task<ApiResponse<AutoAssignmentConfigVM>> SaveConfig(AutoAssignmentConfigVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<AutoAssignmentConfigVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

                var existing = await _context.AutoAssignmentConfigs
                    .Where(x => x.Organizationid == orgId)
                    .FirstOrDefaultAsync();

                if (existing != null)
                {
                    existing.IsEnabled = model.IsEnabled;
                    existing.MaxChatsPerAgent = model.MaxChatsPerAgent;
                    existing.AssignmentMode = model.AssignmentMode ?? "least-busy";
                    _context.AutoAssignmentConfigs.Update(existing);
                }
                else
                {
                    _context.AutoAssignmentConfigs.Add(new AutoAssignmentConfig
                    {
                        Organizationid = orgId,
                        IsEnabled = model.IsEnabled,
                        MaxChatsPerAgent = model.MaxChatsPerAgent,
                        AssignmentMode = model.AssignmentMode ?? "least-busy"
                    });
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<AutoAssignmentConfigVM>() { IsSuccess = true, Message = ApiMessages.Success };
            }
            catch (Exception)
            {
                return new ApiResponse<AutoAssignmentConfigVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }
    }
}
