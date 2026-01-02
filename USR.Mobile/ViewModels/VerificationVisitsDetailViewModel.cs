
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Views.Supervisor;
using USR.Mobile.Translations;

namespace USR.Mobile.ViewModels
{
    public class VerificationVisitsDetailViewModel:LocalBaseViewModel
    {
        public VerificationVisitsDetailViewModel(int id)
        {

            var visits = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "Id", id.ToString());

            VerificationVisitHousehold = (VerificationVisitHousehold)visits;
            
            var PendingVerification = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            if (VerificationVisitHousehold.StatusId == PendingVerification.Id && !VerificationVisitHousehold.Reassigned)
            {
                IsPendingReassignment = true;
            }
        }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        private bool isPendingReassignment;
        public bool IsPendingReassignment
        {
            get => isPendingReassignment;
            set
            {
                SetProperty(ref isPendingReassignment, value);
            }
        }
     
    }
}
