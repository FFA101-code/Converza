using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.ImplementRepository
{
    public class CannedResponseRepository : ICannedResponseRepository
    {
        private readonly converzaContext _context;

        public CannedResponseRepository(converzaContext context)
        {
            _context = context;
        }

        public async Task<List<CannedResponseVM>> GetAll(long userId)
        {
            return await _context.CannedResponses
                .Where(x => x.IsActive && (!x.IsPersonal || x.CreatedBy == userId))
                .OrderByDescending(x => x.CreatedOn)
                .Select(x => new CannedResponseVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    Content = x.Content,
                    Shortcut = x.Shortcut,
                    CategoryId = x.CategoryId,
                    IsPersonal = x.IsPersonal,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    CreatedOn = x.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<List<CannedResponseVM>> Search(string query, long userId)
        {
            var q = query.ToLower();
            return await _context.CannedResponses
                .Where(x => x.IsActive && (!x.IsPersonal || x.CreatedBy == userId) &&
                    (x.Title.ToLower().Contains(q) || x.Content.ToLower().Contains(q) || x.Shortcut.ToLower().Contains(q)))
                .OrderByDescending(x => x.CreatedOn)
                .Select(x => new CannedResponseVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    Content = x.Content,
                    Shortcut = x.Shortcut,
                    CategoryId = x.CategoryId,
                    IsPersonal = x.IsPersonal,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    CreatedOn = x.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<int> Save(CannedResponseVM model)
        {
            try
            {
                if (model.Id > 0)
                {
                    var existing = await _context.CannedResponses.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                    if (existing == null) return 0;

                    existing.Title = model.Title;
                    existing.Content = model.Content;
                    existing.Shortcut = model.Shortcut;
                    existing.CategoryId = model.CategoryId;
                    existing.IsPersonal = model.IsPersonal;
                    existing.IsActive = model.IsActive;
                    _context.CannedResponses.Update(existing);
                }
                else
                {
                    var entity = new CannedResponse
                    {
                        Title = model.Title,
                        Content = model.Content,
                        Shortcut = model.Shortcut,
                        CategoryId = model.CategoryId,
                        CreatedBy = model.CreatedBy,
                        CreatedOn = DateTime.UtcNow,
                        IsActive = true,
                        IsPersonal = model.IsPersonal
                    };
                    _context.CannedResponses.Add(entity);
                }

                return await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<int> Delete(long id)
        {
            var entity = await _context.CannedResponses.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (entity == null) return 0;

            entity.IsActive = false;
            _context.CannedResponses.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<CannedResponseCategoryVM>> GetCategories()
        {
            return await _context.CannedResponseCategories
                .Select(x => new CannedResponseCategoryVM { Id = x.Id, Name = x.Name })
                .ToListAsync();
        }

        public async Task<int> SaveCategory(CannedResponseCategoryVM model)
        {
            try
            {
                if (model.Id > 0)
                {
                    var existing = await _context.CannedResponseCategories.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                    if (existing == null) return 0;
                    existing.Name = model.Name;
                    _context.CannedResponseCategories.Update(existing);
                }
                else
                {
                    _context.CannedResponseCategories.Add(new CannedResponseCategory { Name = model.Name });
                }

                return await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
