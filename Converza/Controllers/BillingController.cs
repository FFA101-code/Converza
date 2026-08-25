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
    public class BillingController : ControllerBase
    {
        private readonly converzaContext _context;

        public BillingController(converzaContext context)
        {
            _context = context;
        }

        // ===== Plans (public) =====

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResponse<List<SubscriptionPlanVM>>> GetPlans()
        {
            try
            {
                var plans = await _context.SubscriptionPlans
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync();

                var result = plans.Select(p => new SubscriptionPlanVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    MonthlyPrice = p.MonthlyPrice,
                    AnnualPrice = p.AnnualPrice,
                    MaxAgents = p.MaxAgents,
                    MaxConversationsPerMonth = p.MaxConversationsPerMonth,
                    HasFacebookIntegration = p.HasFacebookIntegration,
                    HasWhatsAppIntegration = p.HasWhatsAppIntegration,
                    HasCsat = p.HasCsat,
                    HasAutoAssignment = p.HasAutoAssignment,
                    HasKnowledgeBase = p.HasKnowledgeBase,
                    HasSla = p.HasSla,
                    HasAnalytics = p.HasAnalytics,
                    HasAuditLogs = p.HasAuditLogs,
                    SortOrder = p.SortOrder,
                    IsActive = p.IsActive
                }).ToList();

                return new ApiResponse<List<SubscriptionPlanVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<SubscriptionPlanVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        // ===== Subscription =====

        [HttpGet]
        public async Task<ApiResponse<OrganizationSubscriptionVM>> GetSubscription()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<OrganizationSubscriptionVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

                var subscription = await _context.OrganizationSubscriptions
                    .Where(x => x.Organizationid == orgId && x.Status != "cancelled")
                    .OrderByDescending(x => x.CreatedOn)
                    .FirstOrDefaultAsync();

                if (subscription == null)
                {
                    return new ApiResponse<OrganizationSubscriptionVM>()
                    {
                        IsSuccess = true,
                        Message = ApiMessages.Success,
                        Result = new OrganizationSubscriptionVM { Status = "no_subscription", PlanName = "Free" }
                    };
                }

                var plan = await _context.SubscriptionPlans.FindAsync(subscription.PlanId);

                return new ApiResponse<OrganizationSubscriptionVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new OrganizationSubscriptionVM
                    {
                        Id = subscription.Id,
                        PlanId = subscription.PlanId,
                        PlanName = plan?.Name ?? "Unknown",
                        Status = subscription.Status,
                        BillingCycle = subscription.BillingCycle,
                        StartDate = subscription.StartDate,
                        EndDate = subscription.EndDate,
                        TrialEndsOn = subscription.TrialEndsOn,
                        IsTrialUsed = subscription.IsTrialUsed,
                        AmountPaid = subscription.AmountPaid,
                        Currency = subscription.Currency
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<OrganizationSubscriptionVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpPost]
        public async Task<ApiResponse<OrganizationSubscriptionVM>> Subscribe(SubscribeRequestVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<OrganizationSubscriptionVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

                var plan = await _context.SubscriptionPlans.FindAsync(model.PlanId);
                if (plan == null)
                    return new ApiResponse<OrganizationSubscriptionVM>() { IsSuccess = false, Message = "Plan not found." };

                // Cancel existing active subscription
                var existingSub = await _context.OrganizationSubscriptions
                    .Where(x => x.Organizationid == orgId && (x.Status == "active" || x.Status == "trial"))
                    .FirstOrDefaultAsync();

                if (existingSub != null)
                {
                    existingSub.Status = "cancelled";
                    existingSub.CancelledOn = DateTime.UtcNow;
                    _context.OrganizationSubscriptions.Update(existingSub);
                }

                decimal amount = model.BillingCycle == "annual" ? plan.AnnualPrice : plan.MonthlyPrice;
                DateTime endDate = model.BillingCycle == "annual"
                    ? DateTime.UtcNow.AddYears(1)
                    : DateTime.UtcNow.AddMonths(1);

                var subscription = new OrganizationSubscription
                {
                    Organizationid = orgId,
                    PlanId = model.PlanId,
                    Status = "active",
                    BillingCycle = model.BillingCycle ?? "monthly",
                    StartDate = DateTime.UtcNow,
                    EndDate = endDate,
                    AmountPaid = amount,
                    Currency = "USD",
                    PaymentMethod = model.PaymentMethod,
                    ExternalSubscriptionId = model.ExternalPaymentId,
                    CreatedOn = DateTime.UtcNow
                };

                _context.OrganizationSubscriptions.Add(subscription);

                // Create billing history record
                _context.BillingHistories.Add(new BillingHistory
                {
                    Organizationid = orgId,
                    SubscriptionId = 0, // Will be set after save
                    InvoiceNumber = "INV-" + orgId + "-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                    Amount = amount,
                    Currency = "USD",
                    Status = "paid",
                    Description = plan.Name + " - " + (model.BillingCycle ?? "monthly"),
                    BillingDate = DateTime.UtcNow,
                    PaidOn = DateTime.UtcNow,
                    PaymentMethod = model.PaymentMethod,
                    ExternalPaymentId = model.ExternalPaymentId
                });

                await _context.SaveChangesAsync();

                return new ApiResponse<OrganizationSubscriptionVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new OrganizationSubscriptionVM
                    {
                        PlanId = plan.Id,
                        PlanName = plan.Name,
                        Status = "active",
                        BillingCycle = model.BillingCycle ?? "monthly",
                        StartDate = subscription.StartDate,
                        EndDate = subscription.EndDate,
                        AmountPaid = amount,
                        Currency = "USD"
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<OrganizationSubscriptionVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpPost]
        public async Task<ApiResponse<string>> StartTrial(int planId)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

                // Check if trial already used
                var existingTrial = await _context.OrganizationSubscriptions
                    .Where(x => x.Organizationid == orgId && x.IsTrialUsed)
                    .AnyAsync();

                if (existingTrial)
                    return new ApiResponse<string>() { IsSuccess = false, Message = "Trial has already been used for this organization." };

                var plan = await _context.SubscriptionPlans.FindAsync(planId);
                if (plan == null)
                    return new ApiResponse<string>() { IsSuccess = false, Message = "Plan not found." };

                _context.OrganizationSubscriptions.Add(new OrganizationSubscription
                {
                    Organizationid = orgId,
                    PlanId = planId,
                    Status = "trial",
                    BillingCycle = "monthly",
                    StartDate = DateTime.UtcNow,
                    TrialEndsOn = DateTime.UtcNow.AddDays(14),
                    IsTrialUsed = true,
                    AmountPaid = 0,
                    Currency = "USD",
                    CreatedOn = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return new ApiResponse<string>() { IsSuccess = true, Message = "14-day trial started successfully.", Result = "ok" };
            }
            catch (Exception)
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpPost]
        public async Task<ApiResponse<string>> CancelSubscription()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

                var subscription = await _context.OrganizationSubscriptions
                    .Where(x => x.Organizationid == orgId && (x.Status == "active" || x.Status == "trial"))
                    .FirstOrDefaultAsync();

                if (subscription == null)
                    return new ApiResponse<string>() { IsSuccess = false, Message = "No active subscription found." };

                subscription.Status = "cancelled";
                subscription.CancelledOn = DateTime.UtcNow;
                _context.OrganizationSubscriptions.Update(subscription);
                await _context.SaveChangesAsync();

                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = "ok" };
            }
            catch (Exception)
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        // ===== Billing History =====

        [HttpGet]
        public async Task<ApiResponse<List<BillingHistoryVM>>> GetBillingHistory()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<BillingHistoryVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var history = await _context.BillingHistories
                    .OrderByDescending(x => x.BillingDate)
                    .ToListAsync();

                var result = history.Select(h => new BillingHistoryVM
                {
                    Id = h.Id,
                    InvoiceNumber = h.InvoiceNumber,
                    Amount = h.Amount,
                    Currency = h.Currency,
                    Status = h.Status,
                    Description = h.Description,
                    BillingDate = h.BillingDate,
                    PaidOn = h.PaidOn,
                    PaymentMethod = h.PaymentMethod
                }).ToList();

                return new ApiResponse<List<BillingHistoryVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<BillingHistoryVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        // ===== Usage =====

        [HttpGet]
        public async Task<ApiResponse<UsageSummaryVM>> GetUsage()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<UsageSummaryVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                int orgId = int.Parse(User.FindFirst("OrganizationId")?.Value ?? "0");

                var subscription = await _context.OrganizationSubscriptions
                    .Where(x => x.Organizationid == orgId && (x.Status == "active" || x.Status == "trial"))
                    .OrderByDescending(x => x.CreatedOn)
                    .FirstOrDefaultAsync();

                SubscriptionPlan plan = null;
                if (subscription != null)
                    plan = await _context.SubscriptionPlans.FindAsync(subscription.PlanId);

                int currentAgents = await _context.Usermasters.Where(x => x.Isactive == true).CountAsync();
                var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                int currentMonthConversations = await _context.Conversations
                    .Where(x => x.Timestamp >= monthStart)
                    .CountAsync();

                var features = new List<string>();
                if (plan != null)
                {
                    if (plan.HasFacebookIntegration) features.Add("Facebook Integration");
                    if (plan.HasWhatsAppIntegration) features.Add("WhatsApp Integration");
                    if (plan.HasCsat) features.Add("CSAT Surveys");
                    if (plan.HasAutoAssignment) features.Add("Auto-Assignment");
                    if (plan.HasKnowledgeBase) features.Add("Knowledge Base");
                    if (plan.HasSla) features.Add("SLA Management");
                    if (plan.HasAnalytics) features.Add("Analytics & Reports");
                    if (plan.HasAuditLogs) features.Add("Audit Logs");
                }

                return new ApiResponse<UsageSummaryVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new UsageSummaryVM
                    {
                        PlanName = plan?.Name ?? "Free",
                        MaxAgents = plan?.MaxAgents ?? 1,
                        CurrentAgents = currentAgents,
                        MaxConversationsPerMonth = plan?.MaxConversationsPerMonth ?? 100,
                        CurrentMonthConversations = currentMonthConversations,
                        TrialEndsOn = subscription?.TrialEndsOn,
                        SubscriptionEndsOn = subscription?.EndDate,
                        Status = subscription?.Status ?? "no_subscription",
                        AvailableFeatures = features
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<UsageSummaryVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }
    }
}
