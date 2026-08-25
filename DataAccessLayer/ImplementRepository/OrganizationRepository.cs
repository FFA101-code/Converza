using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Common;

namespace DataAccessLayer.ImplementRepository
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private converzaContext _context = null;
        public OrganizationRepository(converzaContext _context)
        {
            this._context = _context;
        }
        public async Task<int> AddOrganization(OrganizationVM organizationVM)
        {
            OrganizationVM ObjReturn = new OrganizationVM();
            try
            {
                Organization organization = new Organization();
                organization.Name = organizationVM.OrgName;
                organization.Address = organizationVM.Address;
                organization.Email = organizationVM.Email;
                organization.Phone = organizationVM.Phone;
                organization.Displayname = organizationVM.Displayname;
                organization.Timezone = organizationVM.Timezone;
                organization.Logo = organizationVM.Logo;
                organization.Orgcolor = organizationVM.Orgcolor;
                organization.ChatResolvedMessage = organizationVM.ChatResolvedMessage;
                organization.WidgetWelcomeMessage = organizationVM.WidgetWelcomeMessage;
                organization.WidgetColor = organizationVM.WidgetColor;
                organization.WidgetPosition = organizationVM.WidgetPosition ?? "bottom-right";
                organization.WidgetButtonText = organizationVM.WidgetButtonText ?? "Chat with us";
                organization.WidgetShowAgentPhoto = organizationVM.WidgetShowAgentPhoto;
                _context.Organizations.Add(organization);

                if (await _context.SaveChangesAsync() == 1)
                {
                    return ObjReturn.ErrorCode = 1;
                }
                else
                {
                    return ObjReturn.ErrorCode = 2;
                }
            }
            catch (Exception ex)
            {

                return ObjReturn.ErrorCode = 3;
            }
        }

        public async Task<OrganizationVM> GetOrganization(int organizationId)
        {
            var _Organizations = await _context.Organizations.Where(x => x.Id == organizationId).FirstOrDefaultAsync();
            OrganizationVM organization = new OrganizationVM();
            try
            {
                if (_Organizations != null)
                {
                    organization.Id = _Organizations.Id;
                    organization.OrgName = _Organizations.Name;
                    organization.Address = _Organizations.Address;
                    organization.Email = _Organizations.Email;
                    organization.Phone = _Organizations.Phone;
                    organization.Displayname = _Organizations.Displayname;
                    organization.Timezone = _Organizations.Timezone;
                    organization.Logo = _Organizations.Logo;
                    organization.Orgcolor = _Organizations.Orgcolor;
                    organization.ChatResolvedMessage = _Organizations.ChatResolvedMessage;
                    organization.WidgetWelcomeMessage = _Organizations.WidgetWelcomeMessage;
                    organization.WidgetColor = _Organizations.WidgetColor;
                    organization.WidgetPosition = _Organizations.WidgetPosition;
                    organization.WidgetButtonText = _Organizations.WidgetButtonText;
                    organization.WidgetShowAgentPhoto = _Organizations.WidgetShowAgentPhoto;
                    organization.CsatEnabled = _Organizations.CsatEnabled;
                    organization.CsatQuestion = _Organizations.CsatQuestion;
                    organization.ErrorCode = 1;
                    return organization;
                }
                else
                {
                    organization.ErrorCode = 2;
                    return organization;
                }
            }
            catch (Exception ex)
            {
                organization.ErrorCode = 3;
                return organization;
            }
        }

        public async Task<int> UpdateOrganization(OrganizationVM model)
        {
            var _Organizations = await _context.Organizations.Where(x=>x.Id== model.Id).FirstOrDefaultAsync();
            OrganizationVM ObjReturn = new OrganizationVM();
            try
            {
                if (_Organizations != null)
                {
                    _Organizations.Name = string.IsNullOrEmpty(model.OrgName)? _Organizations.Name:model.OrgName;
                    _Organizations.Address = string.IsNullOrEmpty(model.Address) ? _Organizations.Address:model.Address;
                    _Organizations.Email = string.IsNullOrEmpty(model.Email) ? _Organizations.Email:model.Email;
                    _Organizations.Phone = string.IsNullOrEmpty(model.Phone) ? _Organizations.Phone:model.Phone;
                    _Organizations.Displayname = string.IsNullOrEmpty(model.Displayname) ? _Organizations.Displayname:model.Displayname;
                    _Organizations.Timezone = string.IsNullOrEmpty(model.Timezone) ? _Organizations.Timezone : model.Timezone;
                    _Organizations.Logo = string.IsNullOrEmpty(model.Logo)? _Organizations.Logo :model.Logo;
                    _Organizations.Orgcolor = string.IsNullOrEmpty(model.Orgcolor)? _Organizations.Orgcolor :model.Orgcolor;
                    _Organizations.ChatResolvedMessage = string.IsNullOrEmpty(_Organizations.ChatResolvedMessage)? _Organizations.ChatResolvedMessage :model.ChatResolvedMessage;
                    _Organizations.WidgetWelcomeMessage = model.WidgetWelcomeMessage ?? _Organizations.WidgetWelcomeMessage;
                    _Organizations.WidgetColor = string.IsNullOrEmpty(model.WidgetColor) ? _Organizations.WidgetColor : model.WidgetColor;
                    _Organizations.WidgetPosition = string.IsNullOrEmpty(model.WidgetPosition) ? _Organizations.WidgetPosition : model.WidgetPosition;
                    _Organizations.WidgetButtonText = string.IsNullOrEmpty(model.WidgetButtonText) ? _Organizations.WidgetButtonText : model.WidgetButtonText;
                    _Organizations.WidgetShowAgentPhoto = model.WidgetShowAgentPhoto;
                    _Organizations.CsatEnabled = model.CsatEnabled;
                    _Organizations.CsatQuestion = model.CsatQuestion ?? _Organizations.CsatQuestion;
                    _context.Organizations.Update(_Organizations);
                    if (await _context.SaveChangesAsync() == 1)
                    {
                        return ObjReturn.ErrorCode = 1;
                    }
                    else
                    {
                        return ObjReturn.ErrorCode = 2;
                    }
                }
                else
                {
                    return ObjReturn.ErrorCode = 3;
                }
            }
            catch (Exception ex)
            {
                return ObjReturn.ErrorCode = 4;
            }
        }
    }
}
