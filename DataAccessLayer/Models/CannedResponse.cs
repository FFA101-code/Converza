using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class CannedResponse
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Shortcut { get; set; }
        public long? CategoryId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsActive { get; set; }
        public bool IsPersonal { get; set; }
    }
}
