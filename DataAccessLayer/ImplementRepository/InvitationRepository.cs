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
    public class InvitationRepository : IInvitationRepository
    {
        private readonly converzaContext _context;

        public InvitationRepository(converzaContext context)
        {
            _context = context;
        }

        public async Task<int> CreateInvitation(InvitationVM model)
        {
            try
            {
                var invitation = new Invitation
                {
                    Email = model.Email,
                    Token = Guid.NewGuid().ToString(),
                    RoleName = model.RoleName ?? "Agent",
                    UserGroupId = model.UserGroupId,
                    InvitedBy = model.InvitedBy,
                    CreatedOn = DateTime.UtcNow,
                    ExpiresOn = DateTime.UtcNow.AddDays(7),
                    IsAccepted = false
                };

                _context.Invitations.Add(invitation);
                await _context.SaveChangesAsync();

                model.Token = invitation.Token;
                model.Id = invitation.Id;
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<InvitationVM> GetInvitationByToken(string token)
        {
            var invitation = await _context.Invitations.IgnoreQueryFilters()
                .Where(x => x.Token == token && !x.IsAccepted && x.ExpiresOn > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (invitation == null) return null;

            // Get org name and inviter name for the invitation view
            var org = await _context.Organizations
                .Where(x => x.Id == invitation.Organizationid)
                .FirstOrDefaultAsync();

            var inviter = await _context.Usermasters.IgnoreQueryFilters()
                .Where(x => x.Userid == invitation.InvitedBy)
                .FirstOrDefaultAsync();

            return new InvitationVM
            {
                Id = invitation.Id,
                Email = invitation.Email,
                Token = invitation.Token,
                RoleName = invitation.RoleName,
                UserGroupId = invitation.UserGroupId,
                InvitedBy = invitation.InvitedBy,
                CreatedOn = invitation.CreatedOn,
                ExpiresOn = invitation.ExpiresOn,
                IsAccepted = invitation.IsAccepted,
                OrganizationName = org?.Name,
                InviterName = inviter != null ? inviter.Firstname + " " + inviter.Lastname : ""
            };
        }

        public async Task<List<InvitationVM>> GetPendingInvitations()
        {
            return await _context.Invitations
                .Where(x => !x.IsAccepted)
                .OrderByDescending(x => x.CreatedOn)
                .Select(x => new InvitationVM
                {
                    Id = x.Id,
                    Email = x.Email,
                    RoleName = x.RoleName,
                    UserGroupId = x.UserGroupId,
                    CreatedOn = x.CreatedOn,
                    ExpiresOn = x.ExpiresOn,
                    IsAccepted = x.IsAccepted
                })
                .ToListAsync();
        }

        public async Task<int> RevokeInvitation(long invitationId)
        {
            var invitation = await _context.Invitations
                .Where(x => x.Id == invitationId && !x.IsAccepted)
                .FirstOrDefaultAsync();

            if (invitation == null) return 0;

            _context.Invitations.Remove(invitation);
            return await _context.SaveChangesAsync();
        }
    }
}
