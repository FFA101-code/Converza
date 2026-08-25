using System.Threading.Tasks;

namespace ChatModule.Services
{
    public interface IWhatsAppService
    {
        Task<bool> ReceiveMessageFromWhatsApp(string Request);
        Task List();
    }
}
