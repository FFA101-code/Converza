using System.Threading.Tasks;

namespace ChatModule.Services
{
    public interface IFacebookService
    {
        Task<bool> ReceiveMessageFromFacebook(string Request);      
        
    }
}
