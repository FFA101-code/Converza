using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.ImplementRepository
{
   public class UpdateFacebookPage  : IUpdateFacebookPageStatus
    {

        private UpdateFacebookPage _context = null;
        public  UpdateFacebookPage (converzaContext _context)
        {
            this._context = _context;
        }

        public static implicit operator UpdateFacebookPage(converzaContext v)
        {
            throw new NotImplementedException();
        }
    }
}
