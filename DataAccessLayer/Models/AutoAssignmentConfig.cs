#nullable disable

namespace DataAccessLayer.Models
{
    public class AutoAssignmentConfig
    {
        public int Id { get; set; }
        public int Organizationid { get; set; }
        public bool IsEnabled { get; set; }
        public int MaxChatsPerAgent { get; set; }
        public string AssignmentMode { get; set; }
    }
}
