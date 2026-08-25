using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
   public interface IWhatsAppRepository
    {
        
       
        Task<int> Delete(int Id);
        Task<int> UpdateWhatsAppPageStatus(int Id, bool IsActive);
        Task<int> List();
        Task<IEnumerable<WhatsappNumber>> GetAllPage();
    }
}
