using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.UserManagment
{
    public class ChangePasswordVM
    {
        public long UserId { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }

    }
}
