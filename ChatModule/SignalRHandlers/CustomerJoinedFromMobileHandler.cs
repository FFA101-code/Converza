using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace ChatModule.SignalRHandlers
{
    public class CustomerJoinedFromMobileHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public CustomerJoinedFromMobileHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context);
        }

        public async Task CustomerJoinedFromMobile(Guid channelId, long customerId, string mobiletoken)
        {
            try
            {
                CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromMobile, "Channel Id:" + channelId + " Customer Id:" + customerId + " MobileToken:" + mobiletoken);

                await _commonHandler.Heartbeat();

                if (channelId == null)
                {
                    CommonFunctions.WriteRequestLog(ServerSideListeners.CustomerJoinedFromMobile, "Null ChannelId");
                    await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.CustomerJoinedFromMobile + " - Null channelId");
                    return;
                }

                // TODO: This logic is broken. Channels dont have groups associated with them rather topics have channels assigned
                string groupName = _dbOperations.GetGroupNameByChannelId(channelId.ToString());

                if (!string.IsNullOrEmpty(groupName))
                {
                    await _chatHub.Groups.AddToGroupAsync(_chatHub.Context.ConnectionId, groupName);
                    CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromMobile, string.Format(RequestLogMessages.GroupNameCustomerConnectionIdMapping, groupName, _chatHub.Context.ConnectionId));
                }
                else
                {
                    CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromMobile, "Customer joined in a channel which does not have group name associated with it.");
                }

                if (customerId > 0)
                {
                    Customer customer = _dbOperations.GetCustomer(customerId);
                    if (customer != null)
                    {
                        if(!string.IsNullOrEmpty(customer.Mobileconnectionid))
                        {
                            _chatHub.Clients.Client(customer.Mobileconnectionid).SendAsync(ClientSideListeners.ForceLogoutListener, Messages.ForceLogout);
                        }

                        customer.Mobileconnectionid = _chatHub.Context.ConnectionId;
                        customer.Mobiletoken = mobiletoken;
                        _dbOperations.UpdateCustomer(customer);

                        CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromMobile, JsonConvert.SerializeObject(customer)); // Request Logging
                    }
                    else
                    {
                        CommonFunctions.WriteRequestLog(ServerSideListeners.CustomerJoinedFromMobile, "Invalid CustomerId");
                        await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.CustomerJoinedFromMobile + " - Invalid CustomerId");
                    }
                }

                // Empty count per customer
                _dbOperations.ResetFcmNotificationsCount(customerId);
            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.CustomerJoinedFromMobile, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.CustomerJoinedFromMobile + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
