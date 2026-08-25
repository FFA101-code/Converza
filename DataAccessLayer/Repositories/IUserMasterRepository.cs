using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.UserManagment;

namespace DataAccessLayer.Repositories
{
    public interface IUserMasterRepository
    {
        public Task<int> Delete(long Id);

        public Task<UserMasterVM> GetById(long UserId);

        public Task<int> Insert(UserMasterVM entity);

        public Task<List<UserMasterVM>> List();

        public Task<int> Update(UserMasterVM entity);

        public Task<LoggedUserVM> UserLogin(LoginVM model);

        public Task<bool> UserLogout(LogoutVM model);

        public Task<bool> ChangePassword(ChangePasswordVM model);

    }
}
