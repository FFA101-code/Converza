using DataAccessLayer.CommonRepository;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ViewModels.ChatHubViewModels;

namespace DataAccessLayer.ImplementRepository
{
    public class FacebookPageRepository: IFacebookPageRepository
    {
        private converzaContext _context = null;

        public FacebookPageRepository(converzaContext _context)
        {
            this._context = _context;
        }

        public async Task<FbPageVM> FirstWithFilter(object Id)
        {
            FbPageVM fbPageVM = new FbPageVM();
            var result =   _context.FbPages.Where(x => x.PageId == (string)Id).FirstOrDefault();
            if (result != null) 
            {
                fbPageVM.Id = result.Id;
                fbPageVM.PageId = result.PageId;
                fbPageVM.AccessToken = result.PageToken;
                fbPageVM.UserId = result.UserId;
            }
            return fbPageVM;
        }

        public async Task<int> InsertRange(IEnumerable<FbPageVM> entity)
        {
            List<FbPageVM> FbPageList = new List<FbPageVM>();
            
            if (entity != null)
            {
                foreach (var item in entity)
                {
                    FbPage FbPages = _context.FbPages.Where(x => x.PageId == item.PageId).FirstOrDefault();

                    if(FbPages == null)
                    {
                        FbPages = new FbPage();

                        FbPages.PageId = item.PageId;
                        FbPages.PageToken = item.AccessToken;
                        FbPages.PageName = item.PageName;
                        FbPages.UserId = item.UserId;
                        FbPages.CreatedOn = DateTime.Now;
                        FbPages.CreatedBy = item.CreatedBy;
                        FbPages.IsActive = true;

                        _context.FbPages.Add(FbPages);
                    }
                    else
                    {
                        FbPages.PageId = item.PageId;
                        FbPages.PageToken = item.AccessToken;
                        FbPages.PageName = item.PageName;
                        FbPages.UserId = item.UserId;
                        FbPages.CreatedOn = DateTime.Now;
                        FbPages.CreatedBy = item.CreatedBy;
                        FbPages.IsActive = true;
                    }

                    await _context.SaveChangesAsync();

                }
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public async Task<IEnumerable<FbPageVM>> List()
        {
            List<FbPageVM> objReturn = new List<FbPageVM>();
            try
            {
                var fbPagesList = await _context.FbPages.ToListAsync();
                if (fbPagesList.Count() > 0)
                {
                    foreach (var item in fbPagesList)
                    {
                        FbPageVM fbPage = new FbPageVM();
                        fbPage.Id = item.Id;
                        fbPage.PageId = item.PageId;
                        fbPage.PageName = item.PageName;
                        fbPage.AccessToken = item.PageToken;
                        fbPage.IsActive = item.IsActive;
                        objReturn.Add(fbPage);
                    }
                }
            }
            catch (Exception ex)
            { }
            return objReturn;
        }

        public async Task<int> UpdateFacebookPageStatus(int Id, bool IsActive)
        {
            int resp;

            try
            {
                var fbPage = await _context.FbPages.Where(x => x.Id == Id).FirstOrDefaultAsync();

                if (fbPage != null)
                {
                    fbPage.IsActive = IsActive;
                    _context.FbPages.Update(fbPage);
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

        //public async Task<FbPageVM> StaticToken(int id)
        //{
        //    try
        //    {
        //        using (HttpClient client = new HttpClient())
        //        {
        //            string requestUrl = $"https://graph.facebook.com/v18.0/{id}?access_token=EAADZA6iZAZAOi0BO969MO6dGW3VzO4ZB5ZA947OPt5XVG9ZBD3ljGensjEbh7s2aOWVZAGZA5GL1OWT1oMVENkHGTZCAqEqRmE1KNGYZBfVUwYxhjh0faR937kHH6lMmYcbqhO4zZBCv6ICCePg2LJLaJ90RwPR9nFzpB2UPnop8zRc0nE179rbFCfEZCigKKqwJxVEZCO4M6PyiY87hJPDHtkJGROJNjY7WNhdBgKyDEpDcY&version=v18.0";

        //            HttpResponseMessage response = await client.GetAsync(requestUrl);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                string responseData = await response.Content.ReadAsStringAsync();
        //                Console.WriteLine(responseData);
        //            }
        //            else
        //            {
        //                Console.WriteLine($"Error: {response.StatusCode}  -  {response.ReasonPhrase}");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Exception: {ex.Message}");
        //    }
        //}


        public async Task<int> Delete(int Id)
        {
            var existing = _context.FbPages.Find(Id);
            _context.Remove(existing);
            return await _context.SaveChangesAsync();
        }
    }
}
