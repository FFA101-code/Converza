#nullable disable

namespace DataAccessLayer.Models
{
    public class ConversationTag
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }
}
