using ChatModule.Constants;
using CorePush.Google;
using DataAccessLayer.CommonFunctions;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using static ChatModule.FcmNotifications.GoogleNotification;

namespace ChatModule.FcmNotifications
{
    public static class FcmNotifications
    {
        public static async Task<ResponseModel> SendNotification(string Title, string Body, string DeviceToken, string ConversationUid, string SenderId, string ServerKey, int FcmNotificationsCount, string source)
        {
            ResponseModel response = new ResponseModel();
            try
            {
              
                /* FCM Sender (Android Device) */
                FcmSettings settings = new FcmSettings()
                {
                    SenderId = SenderId,
                    ServerKey = ServerKey,
                };
                HttpClient httpClient = new HttpClient();

                string authorizationKey = string.Format("keyy={0}", settings.ServerKey);
                string deviceToken = DeviceToken;

                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authorizationKey);
                httpClient.DefaultRequestHeaders.Accept
                        .Add(new MediaTypeWithQualityHeaderValue("application/json"));

                DataPayload dataPayload = new DataPayload();
                dataPayload.Title = Title;
                dataPayload.Body = Body;
                dataPayload.NotificationsCount = FcmNotificationsCount;
                dataPayload.ConversationUid = ConversationUid;
                GoogleNotification notification = new GoogleNotification();
                notification.Data = dataPayload;

                //IOS 
                if (source.Contains("IOS"))
                {
                    NotificationPayload notificationPayload = new NotificationPayload();
                    notificationPayload.Title = Title;
                    notificationPayload.Body = Body;
                    notificationPayload.Sound = "default";
                    notification.Notification = notificationPayload;
                }

                var fcm = new FcmSender(settings, httpClient);
                var fcmSendResponse = await fcm.SendAsync(deviceToken, notification);
                CommonFunctions.WriteRequestLog(RequestLogMessages.FcmSendResponse, JsonConvert.SerializeObject(fcmSendResponse));
                CommonFunctions.WriteRequestLog(RequestLogMessages.FcmNotification, JsonConvert.SerializeObject(notification));
                if (fcmSendResponse.IsSuccess())
                {
                    response.IsSuccess = true;
                    response.Message = Body;
                    response.Title = Title;
                    return response;
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = fcmSendResponse.Results[0].Error;
                    return response;
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.WriteErrorLog("Exception", ex);
                response.IsSuccess = false;
                response.Message = "Something went wrong";
                return response;
            }
        }
    }
   
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }       
        public string Message { get; set; }
        public string Title { get; set; }
    }
    public class GoogleNotification
    {
        [JsonProperty("data")]
        public DataPayload Data { get; set; }
        [JsonProperty("notification")]
        public NotificationPayload Notification { get; set; }

        public class DataPayload
        {
            [JsonProperty("title")]
            public string Title { get; set; }
            [JsonProperty("body")]
            public string Body { get; set; }
            [JsonProperty("conversationuid")]
            public string ConversationUid { get; set; }
            [JsonProperty("count")]
            public int NotificationsCount { get; set; }
        }

        public class NotificationPayload
        {
            [JsonProperty("title")]
            public string Title { get; set; }
            [JsonProperty("body")]
            public string Body { get; set; }
            [JsonProperty("sound")]
            public string Sound { get; set; }

        }

    }
}
