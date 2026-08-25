using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using DataAccessLayer.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TimeZoneConverter;
using ViewModels.Common;

namespace DataAccessLayer.ImplementRepository
{
    public class BusinessHoursRepository : IBusinessHoursRepository
    {
        private converzaContext _context = null;
        private readonly ITenantService _tenantService;

        public BusinessHoursRepository(converzaContext _context, ITenantService tenantService)
        {
            this._context = _context;
            _tenantService = tenantService;
        }

        public async Task<int> AddBusinessHours(BusinessVM entity)
        {
            int resp=-1;
            try
            {
                var Org = await _context.Organizations.Where(x => x.Id == _tenantService.GetTenantId()).FirstOrDefaultAsync();
                var data = await _context.Businesses.Where(x => x.Organizationid == Org.Id || x.BusinessId == entity.BusinessId).ToListAsync();
                var Listbusiness = await _context.Businesses.ToListAsync();
                
                if (Listbusiness.Count > 0)
                {
                    var myList = Listbusiness.Select(w => { 
                        w.IsActive = false;
                        w.Organizationid = Org.Id;
                        return w; 
                    }).ToList();
                    _context.Businesses.UpdateRange(myList);
                     await _context.SaveChangesAsync();
                }

                if (entity != null && Org != null)
                {
                    Business business = new Business();
                    business.Name = entity.name;
                    business.Description = entity.description;
                    business.OfflineMessage = entity.OfflineMessage;
                    business.OnlineMessage = entity.OnlineMessage;
                    business.IsActive = entity.is_active;
                    business.Organizationid = Org.Id;
                    _context.Businesses.Add(business);
                    resp = await _context.SaveChangesAsync();

                    if (entity.BusinessDays.Count > 0)
                    {
                        foreach (var item in entity.BusinessDays)
                        {
                            Businessday businessDay = new Businessday();
                            businessDay.BusinessId = business.BusinessId;
                            businessDay.DayIndex = item.day_index;
                            businessDay.IsActive = item.is_active;

                            _context.Businessdays.Add(businessDay);
                            resp = await _context.SaveChangesAsync();
                            if (item.BusinessHours.Count > 0)
                            {
                                foreach (var hours in item.BusinessHours)
                                {
                                    Businesshour businesshour = new Businesshour();
                                    businesshour.DayId = businessDay.DayId;
                                    businesshour.EndTime = hours.end_time;
                                    businesshour.StartTime = hours.start_time;
                                    _context.Businesshours.Add(businesshour);
                                    resp = await _context.SaveChangesAsync();
                                }
                            }
                        }
                    }
                }         
                else
                {
                    resp = 0;//for null
                }
            }
            catch (Exception ex)
            {
                resp = 3;//Exception
            }
            
            return resp;
        }

        public async Task<int> UpdateBusinessHours(BusinessVM entity)
        {
            int resp = -1;
            try
            {
                var data = await _context.Businesses.Where(x=>x.BusinessId == entity.BusinessId).FirstOrDefaultAsync();
                
                if (entity.is_active)
                {
                    var Listbusiness = await _context.Businesses.ToListAsync();
                    if (Listbusiness.Count > 0)
                    {
                        var myList = Listbusiness.Select(w => {
                            w.IsActive = false;
                            w.Organizationid = data.Organizationid;
                            return w; 
                        
                        }).ToList();
                        _context.Businesses.UpdateRange(myList);
                        await _context.SaveChangesAsync();
                    }
                }

                if (data != null)
                {
                    var businessDays = await _context.Businessdays.Where(x =>x.BusinessId==data.BusinessId).ToListAsync();
                    var businessDaysId = businessDays.Select(x => x.DayId).ToList();
                    var businessHours = await _context.Businesshours.Where(x => businessDaysId.Contains(x.DayId ?? 0)).ToListAsync();

                    _context.Businesshours.RemoveRange(businessHours);
                    await _context.SaveChangesAsync();

                    _context.Businessdays.RemoveRange(businessDays);
                    await _context.SaveChangesAsync();

                    _context.Businesses.Remove(data);
                    await _context.SaveChangesAsync();


                    if (entity != null)
                    {
                        Business business = new Business();
                        business.Name = entity.name;
                        business.Description = entity.description;
                        business.OfflineMessage = entity.OfflineMessage;
                        business.OnlineMessage = entity.OnlineMessage;
                        business.IsActive = entity.is_active;
                        business.Organizationid = data.Organizationid;

                        _context.Businesses.Add(business);
                        resp = await _context.SaveChangesAsync();

                        if (entity.BusinessDays.Count > 0)
                        {
                            foreach (var item in entity.BusinessDays)
                            {
                                Businessday businessDay = new Businessday();
                                businessDay.BusinessId = business.BusinessId;
                                businessDay.DayIndex = item.day_index;
                                businessDay.IsActive = item.is_active;

                                _context.Businessdays.Add(businessDay);
                                resp = await _context.SaveChangesAsync();
                                if (item.BusinessHours.Count > 0)
                                {
                                    foreach (var hours in item.BusinessHours)
                                    {
                                        Businesshour businesshour = new Businesshour();
                                        businesshour.DayId = businessDay.DayId;
                                        businesshour.EndTime = hours.end_time;
                                        businesshour.StartTime = hours.start_time;
                                        _context.Businesshours.Add(businesshour);
                                        resp = await _context.SaveChangesAsync();
                                    }
                                }
                            }
                        }
                    }

                }
                else
                {
                    resp = 0;//for null
                }
            }
            catch (Exception ex)
            {
                resp = 3;//Exception
            }

            return resp;
        }

        public async Task<List<BusinessVM>> GetAllBusinessHours()
        {
            List<BusinessVM> listBusiness = new List<BusinessVM>();
            try
            {
                var data = await List();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        BusinessVM obj = new BusinessVM();
                        obj.BusinessId = item.BusinessId;
                        obj.name = item.Name;
                        obj.description = item.Description;
                        obj.OfflineMessage = item.OfflineMessage;
                       
                        obj.OnlineMessage = item.OnlineMessage;
                        obj.is_active = item.IsActive;
                        listBusiness.Add(obj);

                        if (item.Businessdays.Count > 0)
                        {
                            obj.BusinessDays = new List<BusinessDay>();
                            foreach (var businessDays in item.Businessdays)
                            {
                                BusinessDay businessDay = new BusinessDay();

                                businessDay.day_index = businessDays.DayIndex;
                                businessDay.is_active = businessDays.IsActive;
                                obj.BusinessDays.Add(businessDay);

                                if (businessDays.Businesshours.Count > 0)
                                {
                                    var BusinesshoursRsp = businessDays.Businesshours.OrderBy(x => x.HourId);
                                    businessDay.BusinessHours = new List<BusinessHour>();

                                    foreach (var businessHours in BusinesshoursRsp)
                                    {
                                        BusinessHour businessHour = new BusinessHour();
                                        businessHour.start_time = businessHours.StartTime;
                                        businessHour.end_time = businessHours.EndTime;

                                        businessDay.BusinessHours.Add(businessHour);
                                    }
                                }
                            }
                        }
                    }
                   
                }

            }
            catch (Exception ex)
            {
            }
            return listBusiness;
        }

        public async Task<BusinessVM> GetBusinessHoursForWidget()
        {
            BusinessVM response = new BusinessVM();

            // Create a new list to store the BusinessDay objects
            List<BusinessDay> businessDays = new List<BusinessDay>();

            try
            {
                int orgId = _tenantService.GetTenantId();
                var data = await FirstWithFilter(x =>x.Organizationid== orgId && x.IsActive);
              
                if (data != null)
                {
                    response.BusinessId = data.BusinessId;
                    response.name = data.Name;
                    response.description = data.Description;
                    response.OfflineMessage = data.OfflineMessage;
                    response.OnlineMessage = data.OnlineMessage;
                    response.is_active = data.IsActive;

                    foreach (var item in data.Businessdays)
                    {
                        // Create a new BusinessDay object
                        BusinessDay businessDay = new BusinessDay
                        {
                            day_index = item.DayIndex,
                            is_active = item.IsActive,
                            BusinessHours = new List<BusinessHour>() // Create a new list to store BusinessHour objects
                        };
                        
                        foreach (var item1 in item.Businesshours)
                        {
                            // Create a new BusinessHour object
                            BusinessHour businessHour = new BusinessHour
                            {
                                start_time = item1.StartTime,
                                end_time = item1.EndTime
                            };

                            // Add the BusinessHour object to the BusinessDay's BusinessHours collection
                            businessDay.BusinessHours.Add(businessHour);
                        }
                        // Add the BusinessDay object to the businessDays collection
                        businessDays.Add(businessDay);
                    }
                    // Assign the businessDays collection to the response.BusinessDays property
                    response.BusinessDays = businessDays;

                }
                
            }
            catch (Exception ex)
            {
            }

            return response;
        }

        public async Task<int> UpdateBusinessHourStatus(int BusinessId, bool Is_Active)
        {
            int resp;

            try
            {
                var business = await _context.Businesses.Where(x => x.BusinessId == BusinessId).FirstOrDefaultAsync();
                var Listbusiness = await _context.Businesses.ToListAsync();
                
                if (Listbusiness.Count > 0)
                {
                    var myList = Listbusiness.Select(w => { 
                        w.IsActive = false;
                        w.Organizationid = business.Organizationid;
                        return w; 
                    }).ToList();
                    _context.Businesses.UpdateRange(myList);
                     await _context.SaveChangesAsync();
                }

                if (business != null && Is_Active)
                {
                    business.IsActive = Is_Active;
                    business.Organizationid = business.Organizationid;
                    _context.Businesses.Update(business);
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

        public async Task<VaildBusinessHourVM> IsValidBusinessHour(string utcTimeDate, int dayIndex)
        {
            bool isWithinBusinessHours = false;
            VaildBusinessHourVM objReturn = new VaildBusinessHourVM();
            string OfflineMessage = string.Empty;

            try
            {
                var Organization = await _context.Organizations.Where(x => x.Id == _tenantService.GetTenantId()).FirstOrDefaultAsync();
                var businesses = (from b in _context.Businesses where b.IsActive == true select b).FirstOrDefault();
                
                //Active businsess
                if (businesses != null)
                {
                    var businesshours = await (from d in _context.Businessdays
                                               join h in _context.Businesshours on d.DayId equals h.DayId
                                               where businesses.Organizationid == Organization.Id && d.DayIndex == dayIndex && businesses.BusinessId == d.BusinessId
                                               select new
                                               {
                                                   StartTime = h.StartTime,
                                                   EndTime = h.EndTime,
                                                   OfflineMessage = businesses.OfflineMessage,
                                                   OnlineMessage = businesses.OnlineMessage
                                               }).ToListAsync();

                    OfflineMessage = businesses.OfflineMessage;

                    if (businesshours.Count > 0)
                    {
                        DateTime clientDateTime = DateTime.ParseExact(utcTimeDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                        foreach (var item in businesshours)
                        {
                            TimeSpan start_TimeSpan = TimeSpan.FromSeconds(item.StartTime ?? 0);
                            string start = start_TimeSpan.ToString(@"hh\:mm\:ss");
                            DateTime businessStartDateTime = ConvertTimeToUTC(start, Organization.Timezone);

                            TimeSpan end_TimeSpan = TimeSpan.FromSeconds(item.EndTime ?? 0);
                            string end = end_TimeSpan.ToString(@"hh\:mm\:ss");
                            DateTime businessEndDateTime = ConvertTimeToUTC(end, Organization.Timezone);

                            isWithinBusinessHours = IsWithinBusinessHours(businessStartDateTime, businessEndDateTime, clientDateTime);
                            if (isWithinBusinessHours)
                            {
                                objReturn.IsOnline = isWithinBusinessHours;
                                objReturn.Message = item.OnlineMessage;
                            }
                            else
                            {
                                objReturn.IsOnline = isWithinBusinessHours;
                                objReturn.Message = item.OfflineMessage;
                            }
                        }
                    }
                    else
                    {
                        objReturn.IsOnline = false;
                        objReturn.Message = businesses.OfflineMessage;
                    }
                }
                else
                {
                    objReturn.IsOnline = true;
                    objReturn.Message = string.Empty;
                }
              
            }
            catch (Exception ex)
            {
                objReturn.IsOnline = false;
                objReturn.Message = OfflineMessage;
            }

            return objReturn;
        }

        private async Task<Business> FirstWithFilter(Expression<Func<Business, bool>> predicate)
        {
            return await _context.Businesses.Where(predicate).AsNoTracking().Include(x => x.Businessdays).ThenInclude(x => x.Businesshours).FirstOrDefaultAsync();
        }

        private async Task<List<Business>> List()
        {
            return await _context.Businesses.AsNoTracking().Include(x => x.Businessdays).ThenInclude(x => x.Businesshours).ToListAsync();
        }

        private bool IsWithinBusinessHours(DateTime businessStart, DateTime businessEnd, DateTime clientTime)
        {
            // Check if the time of day is within the business hours
            if (clientTime >= businessStart && clientTime <= businessEnd)
            {
                return true;
            }

            return false;
        }

        private DateTime ConvertTimeToUTC(string time, string timezone)
        {
            //TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timezone);
            TimeZoneInfo zone = TZConvert.GetTimeZoneInfo(timezone);
            DateTime UTCTime = TimeZoneInfo.ConvertTimeToUtc(Convert.ToDateTime(time), zone);
            return UTCTime;
        }

    }
}
