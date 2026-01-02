using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.ViewModels.Email
{
    public class ConfirmEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class ActivateUserEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }

        public string Password { get; set; }
    }
    public class DeactivateUserEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }

        public string Password { get; set; }
    }
    public class UnlockUserEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }

        public string Password { get; set; }
    }



    public class ConfirmPinEmail : EmailGlobal
    {
        public string Pin { get; set; }
        public string UserName { get; set; }
        public string UserGroup { get; set; }
    }
    public class ApprovedEmail : EmailGlobal
    {
        public string UserName { get; set; }
        public string Approver { get; set; }
    }
    public class ChangePasswordEmail : EmailGlobal
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class PasswordResetRequestEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }
    }
    public class PasswordChangeSuccessEmail : EmailGlobal
    {
    }
    public class PasswordResetSuccessEmail : EmailGlobal
    {
    }
   
    public class ChangePinEmail : EmailGlobal
    {
        public string UserGroup{ get; set; }
        public string UserName { get; set; }
        public string Pin { get; set; }
    }
}
