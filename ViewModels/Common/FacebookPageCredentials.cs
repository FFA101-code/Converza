namespace ViewModels.Common
{
    /// <summary>
    /// Per-call override for the Facebook page used when posting a message.
    /// Pass this to <c>IMessageSender</c> to use a page/token other than the configured default
    /// (e.g. the token stored on the tenant's FbPage row).
    /// Any property left null falls back to the configured AppSettings value.
    /// </summary>
    public class FacebookPageCredentials
    {
        public string PageId { get; set; }
        public string PageToken { get; set; }
    }
}
