using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels.Customers;

namespace DataAccessLayer.ImplementRepository
{
    public class CustomerRepository: IGenericRepository<CustomerVM>
    {
        private converzaContext _context = null;
        public CustomerRepository(converzaContext _context)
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

        public async  Task<CustomerVM> FirstWithFilter(object Id)
        {
            CustomerVM customerVM = new CustomerVM();
            try
            {
                Customer clientInfo = null;
                if (Convert.ToString(Id).Contains("@"))
                {
                    clientInfo = await _context.Customers.Where(x => x.Emailaddress == (string)Id).FirstOrDefaultAsync();
                }
                else 
                {
                    clientInfo = await _context.Customers.Where(x => x.Id == Convert.ToInt64(Id)).FirstOrDefaultAsync();
                }              
                
                if (clientInfo != null)
                {
                    customerVM.Id = clientInfo.Id;
                    customerVM.FullName = clientInfo.Fullname;
                    customerVM.Cnic = clientInfo.Cnic;
                    customerVM.EmailAddress = clientInfo.Emailaddress;
                    customerVM.ContactNo = clientInfo.Contactno;                    
                    customerVM.Mobiletoken = clientInfo.Mobiletoken;                    
                }
            }
            catch (Exception ex) 
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Customer Repository - FirstWithFilter", ex);
            }            
            return customerVM;
        }

        public async Task<int> Insert(CustomerVM entity)
        {
            try
            {
                Customer customer = new Customer();
                var response = await _context.Customers.Where(x => x.Emailaddress == entity.EmailAddress).FirstOrDefaultAsync();
                if (response == null)
                {
                    customer.Fullname = entity.FullName;
                    customer.Emailaddress = entity.EmailAddress;
                    customer.Contactno = entity.ContactNo;
                    customer.Cnic = entity.Cnic;
                    customer.Ipaddress = entity.IpAddress;
                    customer.Connectionid = entity.Connectionid;
                    customer.Createddate = DateTime.Now;
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                    return (int)customer.Id;
                }
                else return 0;
            }
            catch (Exception ex) 
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Customer Repository - Insert", ex);
                return 0;
            }
        }

        public Task<int> InsertRange(IEnumerable<CustomerVM> entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<CustomerVM>> List()
        {
            throw new NotImplementedException();
        }

        public Task<List<CustomerVM>> ListWithFilter(object Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(CustomerVM entity)
        {
            try
            {
                var clientInfo = _context.Customers.Where(x => x.Id == entity.Id).FirstOrDefaultAsync().Result;

                if (clientInfo != null && entity.Mobiletoken == "valid")
                {
                    clientInfo.Mobiletoken = null;
                    _context.Customers.Update(clientInfo);
                    await _context.SaveChangesAsync();
                    return 1;
                }
                else
                {

                    if (clientInfo != null)
                    {
                        clientInfo.Fullname = entity.FullName;
                        clientInfo.Cnic = entity.Cnic;
                        clientInfo.Contactno = entity.ContactNo;
                        clientInfo.Emailaddress = entity.EmailAddress;
                        _context.Customers.Update(clientInfo);
                        await _context.SaveChangesAsync();
                        return 1;
                    }
                    else
                        return 0;
                }
            }
            catch (Exception ex) 
            {
                CommonFunctions.CommonFunctions.WriteErrorLog("Customer Repository - Update", ex);
                return 0;
            }
           
        }

        public Task<int> UpdateRange(IEnumerable<CustomerVM> entity)
        {
            throw new NotImplementedException();
        }
    }
}
