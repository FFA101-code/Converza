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
    public class AuditLogController : ControllerBase
    {
        private readonly converzaContext _context;

        public AuditLogController(converzaContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ApiResponse<List<AuditLogVM>>> GetLogs(AuditLogFilterVM filter)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<AuditLogVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var query = _context.AuditLogs.AsQueryable();

                if (filter.UserId.HasValue && filter.UserId > 0)
                    query = query.Where(x => x.UserId == filter.UserId.Value);

                if (!string.IsNullOrEmpty(filter.Action))
                    query = query.Where(x => x.Action == filter.Action);

                if (!string.IsNullOrEmpty(filter.EntityType))
                    query = query.Where(x => x.EntityType == filter.EntityType);

                if (filter.StartDate.HasValue)
                    query = query.Where(x => x.CreatedOn >= filter.StartDate.Value);

                if (filter.EndDate.HasValue)
                    query = query.Where(x => x.CreatedOn <= filter.EndDate.Value);

                var logs = await query
                    .OrderByDescending(x => x.CreatedOn)
                    .Skip((filter.PageNo - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .ToListAsync();

                var result = logs.Select(l => new AuditLogVM
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    UserName = l.UserName,
                    Action = l.Action,
                    EntityType = l.EntityType,
                    EntityId = l.EntityId,
                    Details = l.Details,
                    IpAddress = l.IpAddress,
                    CreatedOn = l.CreatedOn
                }).ToList();

                return new ApiResponse<List<AuditLogVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<AuditLogVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<string>>> GetActionTypes()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<string>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var actions = await _context.AuditLogs
                    .Select(x => x.Action)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToListAsync();

                return new ApiResponse<List<string>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = actions
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<string>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<List<string>>> GetEntityTypes()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<string>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var entities = await _context.AuditLogs
                    .Select(x => x.EntityType)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToListAsync();

                return new ApiResponse<List<string>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = entities
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<string>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }
    }
}
