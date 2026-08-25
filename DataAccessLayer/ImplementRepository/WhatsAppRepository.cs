using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;

namespace DataAccessLayer.ImplementRepository
{
    public class WhatsAppRepository : IWhatsAppRepository
    {
        private converzaContext _context = null;

        public WhatsAppRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public async Task<int> Delete(int Id)
        {
            var existing = _context.WhatsappNumbers.Find(Id);
            _context.Remove(existing);
            return await _context.SaveChangesAsync();
        }

        async Task<int> IWhatsAppRepository.UpdateWhatsAppPageStatus(int Id, bool IsActive)
        { 
         
            int resp;

            try
            {
                var whatsappNumber = await _context.WhatsappNumbers.Where(x => x.Id == Id).FirstOrDefaultAsync();

                if (whatsappNumber != null)
                {
                    whatsappNumber.IsActive = IsActive;
                    _ = _context.WhatsappNumbers.Update(whatsappNumber);
                    resp = await _context.SaveChangesAsync();
                }
                else
                {
                    resp = 0;
                }

            }
            catch (Exception ex)
            {
                resp = 2;
            }
            return resp;
        }

        Task<int> IWhatsAppRepository.List()
        {
            throw new NotImplementedException();
        }

        Task<int> IWhatsAppRepository.Delete(int Id)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<WhatsappNumber>> IWhatsAppRepository.GetAllPage()
        {
            throw new NotImplementedException();
        }
    }
         
    }
 