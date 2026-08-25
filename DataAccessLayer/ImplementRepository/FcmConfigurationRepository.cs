using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.FCM;

namespace DataAccessLayer.ImplementRepository
{
    public class FcmConfigurationRepository : IGenericRepository<FcmConfigurationVM>
    {
        private converzaContext _context = null;
        public FcmConfigurationRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public Task<int> Delete(object Id)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteRange(List<long> userIds)
        {
            throw new NotImplementedException();
        }

        public async Task<FcmConfigurationVM> FirstWithFilter(object Id)
        {
            FcmConfigurationVM Objfcmconfiguration = new FcmConfigurationVM();

            try
            {
                var fcmconfiguration = await _context.Fcmconfigurations.Where(x => x.Id == (int)Id).FirstOrDefaultAsync();
                if (fcmconfiguration != null)
                {
                    Objfcmconfiguration.Id = fcmconfiguration.Id;
                    Objfcmconfiguration.Senderid = fcmconfiguration.Senderid;
                    Objfcmconfiguration.Serverkey = fcmconfiguration.Serverkey;
                    Objfcmconfiguration.Iscustomer = fcmconfiguration.Iscustomer;
                    Objfcmconfiguration.Apptype = fcmconfiguration.Apptype;

                }
            }
            catch (Exception ex)
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Fcm Configuration Repository - FirstWithFilter", ex);
                return Objfcmconfiguration;
            }

            return Objfcmconfiguration;
        }

        public async Task<int> Insert(FcmConfigurationVM entity)
        {
            try
            {
                Fcmconfiguration fcmconfiguration = new Fcmconfiguration();

                fcmconfiguration.Senderid = entity.Senderid;
                fcmconfiguration.Serverkey = entity.Serverkey;
                fcmconfiguration.Iscustomer = entity.Iscustomer;
                fcmconfiguration.Apptype = entity.Apptype;
               
                _context.Fcmconfigurations.Add(fcmconfiguration);
                return await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Fcm Configuration Repository - Insert", ex);
                return 0;
            }
        }

        public Task<int> InsertRange(IEnumerable<FcmConfigurationVM> entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<FcmConfigurationVM>> List()
        {
            List<FcmConfigurationVM> fcmconfigurationList = new List<FcmConfigurationVM>();

            try
            {
                var fcmconfigurations = await _context.Fcmconfigurations.ToListAsync();
                if (fcmconfigurations.Count > 0)
                {
                    foreach (var item in fcmconfigurations)
                    {
                        FcmConfigurationVM fcmconfiguration = new FcmConfigurationVM();
                        fcmconfiguration.Id = item.Id;
                        fcmconfiguration.Senderid = item.Senderid;
                        fcmconfiguration.Serverkey = item.Serverkey;
                        fcmconfiguration.Iscustomer = item.Iscustomer;
                        fcmconfiguration.Apptype = item.Apptype;
                        fcmconfigurationList.Add(fcmconfiguration);
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Fcm Configuration Repository - List", ex);
                return fcmconfigurationList;
            }


            return fcmconfigurationList;
        }

        public Task<List<FcmConfigurationVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(FcmConfigurationVM entity)
        {
            try
            {
                var fcmconfiguration = await _context.Fcmconfigurations.Where(x => x.Id == entity.Id).FirstOrDefaultAsync();
                if (fcmconfiguration != null)
                {
                    fcmconfiguration.Senderid = entity.Senderid;
                    fcmconfiguration.Serverkey = entity.Serverkey;
                    fcmconfiguration.Iscustomer = entity.Iscustomer;
                    fcmconfiguration.Apptype = entity.Apptype;

                    _context.Fcmconfigurations.Update(fcmconfiguration);
                    return await _context.SaveChangesAsync();
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Fcm Configuration Repository - Update", ex);
                return 2;
            }
        }

        public Task<int> UpdateRange(IEnumerable<FcmConfigurationVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
