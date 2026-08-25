using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ViewModels.UserManagment
{
    public class LogoutVM
    {
        [Required]
        public long UserId { get; set; }

        [Required]
        public int CallerAppType { get; set; }

    }
}
