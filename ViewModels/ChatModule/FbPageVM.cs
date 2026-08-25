using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.ChatHubViewModels
{
    public class FbPageVM
    {        
        public int Id { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public string AccessToken { get; set; }
        public string CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public bool? IsActive { get; set; }
        public string UserId { get; set; }
    }
}
