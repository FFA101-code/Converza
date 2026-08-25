using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.Repositories
{
    public interface IBusinessHoursRepository
    {

        Task<int> AddBusinessHours(BusinessVM businessVM);
        Task<int> UpdateBusinessHours(BusinessVM businessVM);
        Task<BusinessVM> GetBusinessHoursForWidget();
        Task<List<BusinessVM>> GetAllBusinessHours();
        Task<int> UpdateBusinessHourStatus(int BusinessId, bool Is_Active);
        Task<VaildBusinessHourVM> IsValidBusinessHour(string utcTime, int dayIndex);


    }
}
