using ChatModule.Common;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Common;
using DataAccessLayer.CommonFunctions;

namespace Converza.Services
{
    public class MessageSender : IMessageSender
    {
        private const string DefaultUltraMsgBaseUrl = "https://api.ultramsg.com";

        private readonly AppSettings _appSettings;

        public MessageSender(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings?.Value ?? new AppSettings();
        }

        public Task SendMessage(HookData msg, string imageUrl = null, string caption = null, UltraMsgCredentials credentials = null)
        {
            return _SendMessage(msg?.Data?.From, imageUrl, caption, credentials);
        }

        public async Task _SendMessage(string number, string imageUrl = null, string caption = null, UltraMsgCredentials credentials = null)
        {
            string baseUrl = FirstNonEmpty(credentials?.BaseUrl, _appSettings.UltraMsgBaseUrl, DefaultUltraMsgBaseUrl);
            string instanceId = FirstNonEmpty(credentials?.InstanceId, _appSettings.UltraMsgInstanceId);
            string token = FirstNonEmpty(credentials?.Token, _appSettings.UltraMsgToken);

            if (string.IsNullOrWhiteSpace(instanceId) || string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException(
                    "UltraMsg credentials are not configured. Set AppSettings:UltraMsgInstanceId and AppSettings:UltraMsgToken, " +
                    "or pass an UltraMsgCredentials instance to this call.");
            }

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                throw new ArgumentException("An image URL is required to send an UltraMsg image message.", nameof(imageUrl));
            }

            var url = baseUrl.TrimEnd('/') + "/" + instanceId + "/messages/image";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("token", token),
                    new KeyValuePair<string, string>("to", number),
                    new KeyValuePair<string, string>("image", imageUrl),
                    new KeyValuePair<string, string>("caption", caption ?? string.Empty)
                });
                var result = await client.PostAsync(url, content);
                string resultContent = await result.Content.ReadAsStringAsync();
                CommonFunctions.WriteRequestLog("UltraMsg SendMessage Response", resultContent);
            }
        }

        public async Task PostRaw(string recipientId, string messageText, FacebookPageCredentials credentials = null)
        {
            string pageId = FirstNonEmpty(credentials?.PageId, _appSettings.FacebookPageId);
            string pageToken = FirstNonEmpty(credentials?.PageToken, _appSettings.FacebookPageToken);

            if (string.IsNullOrWhiteSpace(pageId) || string.IsNullOrWhiteSpace(pageToken))
            {
                throw new InvalidOperationException(
                    "Facebook page credentials are not configured. Set AppSettings:FacebookPageId and AppSettings:FacebookPageToken, " +
                    "or pass a FacebookPageCredentials instance to this call.");
            }

            string apiVersion = FirstNonEmpty(_appSettings.FacebookApiVersion, CommonFunctions.FacebookApiVersion);

            string postParameters = string.Format(
                "access_token={0}&recipient={1}&message={2}",
                pageToken,
                "{ id:" + recipientId + "}",
                "{ text:\"" + messageText + "\"}");

            var client = new HttpClient();
            var response = await client.PostAsync(
                string.Format(ChatModule.Constants.FacebookURLs.PostMessage, apiVersion, pageId),
                new StringContent(postParameters, Encoding.UTF8, "application/json"));

            string resultContent = await response.Content.ReadAsStringAsync();
            CommonFunctions.WriteRequestLog("Facebook PostRaw Response", resultContent);
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }
    }
}
