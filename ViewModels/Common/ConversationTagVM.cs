namespace ViewModels.Common
{
    public class ConversationTagVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }

    public class AssignTagVM
    {
        public long ConversationId { get; set; }
        public long TagId { get; set; }
    }
}
