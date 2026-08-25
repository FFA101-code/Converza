namespace ViewModels.Common
{
    /// <summary>
    /// Per-call override for the UltraMsg gateway credentials.
    /// Pass this to <c>IMessageSender</c> to use a token other than the one in appsettings.
    /// Any property left null falls back to the configured AppSettings value.
    /// </summary>
    public class UltraMsgCredentials
    {
        public string BaseUrl { get; set; }
        public string InstanceId { get; set; }
        public string Token { get; set; }
    }
}
