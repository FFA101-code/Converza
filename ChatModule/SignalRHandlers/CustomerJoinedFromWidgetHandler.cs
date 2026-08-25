using ChatModule.Constants;
using ChatModule.Helpers;
using ChatModule.Hubs;
using DataAccessLayer.CommonFunctions;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace ChatModule.SignalRHandlers
{
    public class CustomerJoinedFromWidgetHandler
    {
        private DbOperations _dbOperations;
        private readonly ChatHub _chatHub;
        private readonly CommonHandler _commonHandler;

        public CustomerJoinedFromWidgetHandler(ChatHub chatHub, converzaContext context, CommonHandler commonHandler)
        {
            _chatHub = chatHub;
            _commonHandler = commonHandler;
            _dbOperations = new DbOperations(context);
        }

        public async Task CutomerJoinedFromWidget(Guid channelId, long customerId)
        {
            try
            {
                // Logging of request
                CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromWidget, "Channel Id:" + channelId + " Customer Id:" + customerId);

                // Keep the websocket connection alive
                await _commonHandler.Heartbeat();

                // Validation check for null channelId
                if (channelId == null)
                {
                    // Logging of validation and send validation error
                    CommonFunctions.WriteRequestLog(ServerSideListeners.CustomerJoinedFromWidget, "Null ChannelId");
                    await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.CustomerJoinedFromWidget + " - Null channelId");
                    return;
                }

                // Update customer connection id
                if (customerId > 0)
                {
                    Customer customer = _dbOperations.GetCustomer(customerId);

                    if (customer != null)
                    {
                        // Log customer details
                        CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromWidget, "CustomerId: " + customerId + " ConnectionId: " + _chatHub.Context.ConnectionId);

                        if (!string.IsNullOrEmpty(customer.Connectionid))
                        {
                            _chatHub.Clients.Client(customer.Connectionid).SendAsync(ClientSideListeners.ForceLogoutListener, Messages.ForceLogout);
                        }

                        // Update connection id
                        customer.Connectionid = _chatHub.Context.ConnectionId;
                        _dbOperations.UpdateCustomer(customer);
                    }
                    else
                    {
                        CommonFunctions.WriteRequestLog(ServerSideListeners.CustomerJoinedFromWidget, "Invalid CustomerId");
                        await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.CustomerJoinedFromWidget + " - Invalid CustomerId");
                    }
                }

                // TODO: This logic is broken. Channels dont have groups associated with them rather topics have channels assigned
                string groupName = _dbOperations.GetGroupNameByChannelId(channelId.ToString());

                if (!string.IsNullOrEmpty(groupName))
                {
                    // Join customer connection in group
                    await _chatHub.Groups.AddToGroupAsync(_chatHub.Context.ConnectionId, groupName);

                    CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromWidget, string.Format(RequestLogMessages.GroupNameCustomerConnectionIdMapping, groupName, _chatHub.Context.ConnectionId));
                }
                else
                {
                    CommonFunctions.WriteRequestLog(RequestLogMessages.CustomerJoinedFromWidget, "Customer joined in a channel which does not have group name associated with it.");
                }

            }
            catch (Exception exception)
            {
                CommonFunctions.WriteErrorLog(ServerSideListeners.CustomerJoinedFromWidget, exception);
                await _chatHub.Clients.Caller.SendAsync(ClientSideListeners.Error, ServerSideListeners.CustomerJoinedFromWidget + "\n" + exception.Message + "\n" + exception.StackTrace);
            }
        }

    }
}
