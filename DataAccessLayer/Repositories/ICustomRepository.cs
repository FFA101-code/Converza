using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public interface ICustomRepository
    {
        Task<string> GetToken(string channelId);
    }
}
