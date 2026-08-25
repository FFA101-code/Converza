using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public class AppSettings
    {
        public string Secret { get; set; }
        public string Issuer { get; set; }
        public string AwsS3AccessKey { get; set; }
        public string AwsS3SecretKey { get; set; }
        public string AwsS3BucketName { get; set; }
        public string WhatsAppBusinessId { get; set; }
        public string WhatsAppToken { get; set; }
        public string ChatHubUrl { get; set; }
        public string FacebookApiVersion { get; set; }
        public string FacebookVerificationToken { get; set; }

        // UltraMsg (WhatsApp gateway) - leave blank in source control, supply per environment
        public string UltraMsgBaseUrl { get; set; }
        public string UltraMsgInstanceId { get; set; }
        public string UltraMsgToken { get; set; }

        // Default Facebook page used by MessageSender.PostRaw when no page is passed in
        public string FacebookPageId { get; set; }
        public string FacebookPageToken { get; set; }
    }
}
