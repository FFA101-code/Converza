using ChatModule.Common;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Services
{
    public interface IMessageSender
    {
        Task SendMessage(HookData msg, string imageUrl = null, string caption = null, UltraMsgCredentials credentials = null);
        Task _SendMessage(string number, string imageUrl = null, string caption = null, UltraMsgCredentials credentials = null);
        Task PostRaw(string recipientId, string messageText, FacebookPageCredentials credentials = null);
    }
}
