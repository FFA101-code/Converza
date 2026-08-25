using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using System;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Common;
using Microsoft.Extensions.Configuration;

namespace DataAccessLayer.CommonFunctions
{
    public static class CommonFunctions
    {
        public static string AwsS3AccessKey = string.Empty;
        public static string AwsS3SecretKey = string.Empty;
        public static string AwsS3BucketName = string.Empty;

        public static string Secret = string.Empty;
        public static string Issuer = string.Empty;
        public static string Audience = string.Empty;

        public static string FacebookApiVersion = string.Empty;
        public static string FacebookVerificationToken = string.Empty;

        public static string PhoneNumberId = string.Empty;
        public static string WhatsAppToken = string.Empty;

        private static string LoggingMode = string.Empty;

        public static string MD5Hash(string input)
        {
            StringBuilder hash = new StringBuilder();
            MD5CryptoServiceProvider md5provider = new MD5CryptoServiceProvider();
            byte[] bytes = md5provider.ComputeHash(new UTF8Encoding().GetBytes(input));

            for (int i = 0; i < bytes.Length; i++)
            {
                hash.Append(bytes[i].ToString("x2"));
            }

            return hash.ToString();
        }

        // Method is not used. Can be deleted.
        public static void GetSystemTimeZonesLog(TimeSpan BaseUtcOffset, string StandardName, string zoneId)
        {
            var evn = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string filePath = Path.Combine(evn, "Logs/LogFileChat") + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";

            bool append = true;
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Dispose();
                append = false;
            }

            using (StreamWriter writer = new StreamWriter(filePath, append))
            {
                writer.WriteLine("-----------------------------------------------------------------------------");
                writer.WriteLine("BaseUtcOffset:" + BaseUtcOffset);
                writer.Write("StandardName:" + StandardName + Environment.NewLine);
                writer.WriteLine("zoneId:" + zoneId);
            }
        }

        public static void WriteRequestLog(string actionName, string request)
        {
            try
            {
                string filePath = string.Empty;
                if (LoggingMode.ToUpper() == "DEVELOPMENT".ToUpper())
                {
                    filePath = @"C:\MultiLoginLogs\" + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
                }
                else
                {
                    var evn = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    filePath = Path.Combine(evn, "Logs") + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
                }

                bool append = true;

                if (!File.Exists(filePath))
                {
                    File.Create(filePath).Dispose();
                    append = false;
                }

                using (StreamWriter writer = new StreamWriter(filePath, append))
                {
                    writer.WriteLine("-----------------------------------------------------------------------------");
                    writer.WriteLine("Date: " + DateTime.Now.ToString());
                    writer.WriteLine("Action Name:" + actionName);
                    writer.WriteLine("Request:" + request + Environment.NewLine);
                }
            }
            catch(Exception exception)
            {

            }
        }
        
        public static void WriteErrorLog(string actionName, Exception ex = null)
        {
            try
            {
                string filePath = string.Empty;
                if (LoggingMode.ToUpper() == "DEVELOPMENT".ToUpper())
                {
                    filePath = @"C:\MultiLoginLogs\" + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
                }
                else
                {
                    var evn = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    filePath = Path.Combine(evn, "Logs") + DateTime.Now.ToString("dd-MM-yyyy") + ".txt";
                }

                bool append = true;

                if (!File.Exists(filePath))
                {
                    File.Create(filePath).Dispose();
                    append = false;
                }

                using (StreamWriter writer = new StreamWriter(filePath, append))
                {
                    writer.WriteLine("-----------------------------------------------------------------------------");
                    writer.WriteLine("Date : " + DateTime.Now.ToString());
                    writer.WriteLine("Action Name:" + actionName);
                    writer.WriteLine("Exception:" + ex + Environment.NewLine);
                }
            }
            catch(Exception exception)
            {

            }
        }

        public static string Facebook = "facebook";
        public static string Whatsapp = "whatsapp";
        
        public enum AccessScops
        {
            GlobalAccess = 0,
            GroupAccess = 1,
            RestrictedAccess = 2,
            GroupRestricted=3
        }

        public enum Tiggerevent
        {
            Conversation = 1,
            AssignedToGroup = 2,
            AssignedToAgent = 3,
            ConversationMultimedia = 4,
            ConversationResolved = 5,
            InitialConversation = 6,
            ConversationGroupChanged = 7
        }

        public enum ConversationStatus 
        {
            Unassigned = 0,
            Assigned = 1,
            Resolved = 2,
            ReOpened = 3
        }

        public enum CallerAppType
        {
            // Web
            Widget = 1,
            AdminPortal = 2,

            // Android
            AndriodCustomer = 3,
            AndroidAdmin = 4,

            // iOS
            IOSCustomer = 5,
            IOSAdmin = 6,

            // Social
            Facebook = 7,
            WhatsApp = 8
        }

        //for creating random names
        public static string GenerateName(int len)
        {
            Random r = new Random();
            string[] consonants = { "b", "c", "d", "f", "g", "h", "j", "k", "l", "m", "l", "n", "p", "q", "r", "s", "sh", "zh", "t", "v", "w", "x" };
            string[] vowels = { "a", "e" };
            string Name = "";
            Name += consonants[r.Next(consonants.Length)].ToUpper();
            Name += vowels[r.Next(vowels.Length)];
            int b = 2;

            while (b < len)
            {
                Name += consonants[r.Next(consonants.Length)];
                b++;
                Name += vowels[r.Next(vowels.Length)];
                b++;
            }

            return Name;
        }

        public async static Task<RemoteCallerInfoVM> GetCallerInfo(string ipAddress)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync("https://ipgeolocation.abstractapi.com/v1/?api_key=91bc82cab5f5469c842b2ac543fdef6d&ip_address="+ ipAddress + ""))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();

                    var data = Newtonsoft.Json.JsonConvert.DeserializeObject<RemoteCallerInfoVM>(apiResponse);
                    return data;
                }
            }
        }

        public async static Task<string> GetPreSignedUrl(string fileName,string AwsS3AccessKey, string AwsS3SecretKey, string AwsS3BucketName)
        {
            try
            {                
                AmazonS3Client client = new AmazonS3Client(AwsS3AccessKey, AwsS3SecretKey, RegionEndpoint.APSoutheast1);
                               
                GetPreSignedUrlRequest request = new GetPreSignedUrlRequest
                {
                    BucketName = AwsS3BucketName,
                    Key = fileName,
                    Expires = DateTime.Now.AddHours(5)
                };
                
                string path = client.GetPreSignedURL(request);               
                return path;

            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if (amazonS3Exception.ErrorCode != null && (amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                    amazonS3Exception.ErrorCode.Equals("InvalidSecurity")))
                {
                    throw new Exception("Please check the AWS Credentials.");
                }
                else
                {
                    throw new Exception(amazonS3Exception.Message);
                }
            }
        }

        public static void LoadAppSettings()
        {
            var configuration = GetConfiguration();
            var section = configuration.GetSection("AppSettings");

            // AWS Configuration
            AwsS3AccessKey = section["AwsS3AccessKey"]; 
            AwsS3SecretKey = section["AwsS3SecretKey"];
            AwsS3BucketName = section["AwsS3BucketName"];

            // Converza Token Configuration
            Secret = section["Secret"]; 
            Issuer = section["Issuer"];
            Audience = section["Issuer"];

            // Facebook Configuration
            FacebookApiVersion = section["FacebookApiVersion"];
            FacebookVerificationToken = section["FacebookVerificationToken"];

            // WhatsApp Configuration
            PhoneNumberId = section["PhoneNumberId"];
            WhatsAppToken = section["WhatsAppToken"];

            // Logging Mode
            LoggingMode = section["LoggingMode"];

        }

        public static IConfiguration GetConfiguration()
        {
            // Code TODO: Move this code to a function and use file name from constants
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddNewtonsoftJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            return builder.Build();
        }

    }
}
