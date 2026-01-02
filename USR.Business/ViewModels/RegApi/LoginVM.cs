using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.RegApi
{
    public class LoginVM
    {
        public string UserId { get; set; }
        public string Pin { get; set; }
        public string Id { get; set; }
    }
    public class ResetPasswordVm
    {
        public string UserId { get; set; }
        public string OldPin { get; set; }
        public string NewPin { get; set; }
    }
}
