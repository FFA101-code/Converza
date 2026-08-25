using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.Repositories
{
    public interface IOrganizationRepository
    {
        Task<int> AddOrganization(OrganizationVM organizationVM);
        Task<OrganizationVM> GetOrganization(int organizationId);
        Task<int> UpdateOrganization(OrganizationVM topicsVM);

    }
}
