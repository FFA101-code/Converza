using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.Repositories
{
    public interface IInvitationRepository
    {
        Task<int> CreateInvitation(InvitationVM model);
        Task<InvitationVM> GetInvitationByToken(string token);
        Task<List<InvitationVM>> GetPendingInvitations();
        Task<int> RevokeInvitation(long invitationId);
    }
}
