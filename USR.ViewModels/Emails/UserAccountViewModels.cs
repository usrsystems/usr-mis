namespace USR.ViewModels.Emails
{
    public class ConfirmEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }



    public class PartnerRejectedEmail : EmailGlobal
    {

        public string PartnerName { get; set; }
        public string DateOfRejection { get; set; }
        public string RejectReason { get; set; }
        public string ContactPersonName { get; set; }
    }

    public class PartnerApprovalEmail : EmailGlobal
    {
        public string PartnerName { get; set; }
        public string ConfirmationLink { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool ServiceProvider { get; set; } = false;
    }

    public class DataRequestApprovalEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FileName { get; set; }
    }
    public class PartnerRegistrationNotification : EmailGlobal
    {
        public string ConfirmationLink { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string TelephoneNo { get; set; }
        public string RegistrationReason { get; set; }
        public string PartnerType { get; set; }
        public string PartnerName { get; set; }
    }

    public class PartnerRegistrationRequest : EmailGlobal
    {
        public string ConfirmationLink { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string TelephoneNo { get; set; }
        public string RegistrationReason { get; set; }
        public string PartnerType { get; set; }
        public string PartnerName { get; set; }
        public string ContactPersonName { get; set; }
    }
    public class ActivateUserEmail : EmailGlobal
    {
        public string ConfirmationLink { get; set; }

        public string Password { get; set; }
    }

    public class SelfRegisterUserEmail : EmailGlobal
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }



    }
    public class SelfRegisterUserApprovalEmail : EmailGlobal
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        public string Approval { get; set; }
        public string Notes { get; set; }
        public string UserName { get; set; }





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
        public string MISLink { get; set; }

        public string EnumeratorQRCode { get; set; }    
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
        public string UserGroup { get; set; }
        public string UserName { get; set; }
        public string Pin { get; set; }
    }

    public class DistrictPlanChangeEmail : EmailGlobal
    {
        public string PlanName { get; set; }
        public string PlanDistrictName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ProposedStartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ProposedEndDate { get; set; }
        public int? HouseholdPopulation { get; set; }
        public int? ProposedHouseholdPopulation { get; set; }
        public string ChangeCreatedBy { get; set; }
        public string ChangeCreatedByRole { get; set; }
        public DateTime? ChangeCreatedOn { get; set; }
        public string ApprovalLink { get; set; }
    }
}
