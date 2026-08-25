using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Converza.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class KnowledgeBaseController : ControllerBase
    {
        private readonly converzaContext _context;

        public KnowledgeBaseController(converzaContext context)
        {
            _context = context;
        }

        // ===== Categories =====

        [HttpGet]
        public async Task<ApiResponse<List<KnowledgeBaseCategoryVM>>> GetCategories()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<KnowledgeBaseCategoryVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var categories = await _context.KnowledgeBaseCategories
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync();

                var articleCounts = await _context.KnowledgeBaseArticles
                    .Where(x => x.IsPublished)
                    .GroupBy(x => x.CategoryId)
                    .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                    .ToListAsync();

                var result = categories.Select(c => new KnowledgeBaseCategoryVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Icon = c.Icon,
                    SortOrder = c.SortOrder,
                    IsActive = c.IsActive,
                    ArticleCount = articleCounts.FirstOrDefault(a => a.CategoryId == c.Id)?.Count ?? 0
                }).ToList();

                return new ApiResponse<List<KnowledgeBaseCategoryVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<KnowledgeBaseCategoryVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpPost]
        public async Task<ApiResponse<KnowledgeBaseCategoryVM>> SaveCategory(KnowledgeBaseCategoryVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<KnowledgeBaseCategoryVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");

                if (model.Id > 0)
                {
                    var existing = await _context.KnowledgeBaseCategories.FindAsync(model.Id);
                    if (existing == null)
                        return new ApiResponse<KnowledgeBaseCategoryVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                    existing.Name = model.Name;
                    existing.Description = model.Description;
                    existing.Icon = model.Icon;
                    existing.SortOrder = model.SortOrder;
                    existing.IsActive = model.IsActive;
                    _context.KnowledgeBaseCategories.Update(existing);
                }
                else
                {
                    _context.KnowledgeBaseCategories.Add(new KnowledgeBaseCategory
                    {
                        Name = model.Name,
                        Description = model.Description,
                        Icon = model.Icon,
                        SortOrder = model.SortOrder,
                        IsActive = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.UtcNow
                    });
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<KnowledgeBaseCategoryVM>() { IsSuccess = true, Message = ApiMessages.Success };
            }
            catch (Exception)
            {
                return new ApiResponse<KnowledgeBaseCategoryVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpDelete]
        public async Task<ApiResponse<string>> DeleteCategory(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var category = await _context.KnowledgeBaseCategories.FindAsync(id);
                if (category == null)
                    return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                // Soft delete - just deactivate
                category.IsActive = false;
                _context.KnowledgeBaseCategories.Update(category);
                await _context.SaveChangesAsync();

                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = "ok" };
            }
            catch (Exception)
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        // ===== Articles =====

        [HttpGet]
        public async Task<ApiResponse<List<KnowledgeBaseArticleVM>>> GetArticles(long? categoryId = null)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<KnowledgeBaseArticleVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var query = _context.KnowledgeBaseArticles.AsQueryable();
                if (categoryId.HasValue && categoryId > 0)
                    query = query.Where(x => x.CategoryId == categoryId.Value);

                var articles = await query.OrderByDescending(x => x.CreatedOn).ToListAsync();
                var categories = await _context.KnowledgeBaseCategories.ToListAsync();
                var users = await _context.Usermasters.Select(x => new { x.Userid, Name = x.Firstname + " " + x.Lastname }).ToListAsync();

                var result = articles.Select(a => new KnowledgeBaseArticleVM
                {
                    Id = a.Id,
                    CategoryId = a.CategoryId,
                    CategoryName = categories.FirstOrDefault(c => c.Id == a.CategoryId)?.Name,
                    Title = a.Title,
                    Content = a.Content,
                    Slug = a.Slug,
                    ViewCount = a.ViewCount,
                    IsPublished = a.IsPublished,
                    CreatedByName = users.FirstOrDefault(u => u.Userid == a.CreatedBy)?.Name,
                    CreatedOn = a.CreatedOn,
                    UpdatedOn = a.UpdatedOn
                }).ToList();

                return new ApiResponse<List<KnowledgeBaseArticleVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<KnowledgeBaseArticleVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        public async Task<ApiResponse<KnowledgeBaseArticleVM>> GetArticle(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var article = await _context.KnowledgeBaseArticles.FindAsync(id);
                if (article == null)
                    return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                // Increment view count
                article.ViewCount++;
                _context.KnowledgeBaseArticles.Update(article);
                await _context.SaveChangesAsync();

                var category = await _context.KnowledgeBaseCategories.FindAsync(article.CategoryId);
                var user = await _context.Usermasters.Where(x => x.Userid == article.CreatedBy).FirstOrDefaultAsync();

                return new ApiResponse<KnowledgeBaseArticleVM>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = new KnowledgeBaseArticleVM
                    {
                        Id = article.Id,
                        CategoryId = article.CategoryId,
                        CategoryName = category?.Name,
                        Title = article.Title,
                        Content = article.Content,
                        Slug = article.Slug,
                        ViewCount = article.ViewCount,
                        IsPublished = article.IsPublished,
                        CreatedByName = user != null ? user.Firstname + " " + user.Lastname : null,
                        CreatedOn = article.CreatedOn,
                        UpdatedOn = article.UpdatedOn
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpPost]
        public async Task<ApiResponse<KnowledgeBaseArticleVM>> SaveArticle(KnowledgeBaseArticleVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");
                string slug = GenerateSlug(model.Title);

                if (model.Id > 0)
                {
                    var existing = await _context.KnowledgeBaseArticles.FindAsync(model.Id);
                    if (existing == null)
                        return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                    existing.CategoryId = model.CategoryId;
                    existing.Title = model.Title;
                    existing.Content = model.Content;
                    existing.Slug = slug;
                    existing.IsPublished = model.IsPublished;
                    existing.UpdatedBy = userId;
                    existing.UpdatedOn = DateTime.UtcNow;
                    _context.KnowledgeBaseArticles.Update(existing);
                }
                else
                {
                    _context.KnowledgeBaseArticles.Add(new KnowledgeBaseArticle
                    {
                        CategoryId = model.CategoryId,
                        Title = model.Title,
                        Content = model.Content,
                        Slug = slug,
                        ViewCount = 0,
                        IsPublished = model.IsPublished,
                        CreatedBy = userId,
                        CreatedOn = DateTime.UtcNow
                    });
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = true, Message = ApiMessages.Success };
            }
            catch (Exception)
            {
                return new ApiResponse<KnowledgeBaseArticleVM>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpDelete]
        public async Task<ApiResponse<string>> DeleteArticle(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            try
            {
                var article = await _context.KnowledgeBaseArticles.FindAsync(id);
                if (article == null)
                    return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.NoDataFound };

                _context.KnowledgeBaseArticles.Remove(article);
                await _context.SaveChangesAsync();

                return new ApiResponse<string>() { IsSuccess = true, Message = ApiMessages.Success, Result = "ok" };
            }
            catch (Exception)
            {
                return new ApiResponse<string>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResponse<List<KnowledgeBaseSearchResultVM>>> Search(string query, int orgId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return new ApiResponse<List<KnowledgeBaseSearchResultVM>>() { IsSuccess = true, Result = new List<KnowledgeBaseSearchResultVM>() };

                var articles = await _context.KnowledgeBaseArticles
                    .IgnoreQueryFilters()
                    .Where(x => x.Organizationid == orgId && x.IsPublished &&
                        (x.Title.Contains(query) || x.Content.Contains(query)))
                    .Take(20)
                    .ToListAsync();

                var categories = await _context.KnowledgeBaseCategories
                    .IgnoreQueryFilters()
                    .Where(x => x.Organizationid == orgId)
                    .ToListAsync();

                var result = articles.Select(a => new KnowledgeBaseSearchResultVM
                {
                    ArticleId = a.Id,
                    Title = a.Title,
                    Snippet = a.Content.Length > 200 ? a.Content.Substring(0, 200) + "..." : a.Content,
                    CategoryName = categories.FirstOrDefault(c => c.Id == a.CategoryId)?.Name
                }).ToList();

                return new ApiResponse<List<KnowledgeBaseSearchResultVM>>()
                {
                    IsSuccess = true,
                    Message = ApiMessages.Success,
                    Result = result
                };
            }
            catch (Exception)
            {
                return new ApiResponse<List<KnowledgeBaseSearchResultVM>>() { IsSuccess = false, Message = ApiMessages.SomethingWentWrong };
            }
        }

        private string GenerateSlug(string title)
        {
            if (string.IsNullOrEmpty(title)) return "";
            string slug = title.ToLower().Trim();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", "-");
            slug = Regex.Replace(slug, @"-+", "-");
            return slug.Trim('-');
        }
    }
}
