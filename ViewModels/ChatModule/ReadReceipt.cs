
namespace ChatModule.Common.ChatHub_Helpers
{
    public class ReadReceiptVM
    {
        public string ConversationUId { get; set; }
        public long ConversationDetailId { get; set; }
        public string TempChatId { get; set; }
        public bool IsSeen { get; set; }
        public long Id { get; set; }
        public int CallerAppType { get; set; }
        
    }

}
