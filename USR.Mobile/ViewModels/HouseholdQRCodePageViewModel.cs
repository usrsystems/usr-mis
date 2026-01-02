
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.ViewModels.DataDownload;

namespace USR.Mobile.ViewModels
{
    public class HouseholdQRCodePageViewModel :LocalBaseViewModel
    {
        public HouseholdQRCodePageViewModel(int id)
        {
            Household = App.Database.GetTableRow< Registration>("Registration", "Id", id.ToString());

            var qrData = new QRCodeViewModel
            {
                TrackingNo = Household.TrackingNo,
                SurveyFormId = Household.UniqueId,
                EnumeratorId = Convert.ToInt32(Household.EnumeratorId),
                Timestamp = DateTime.UtcNow
            };

            var payload = JsonSerializer.Serialize(qrData);

            Household.SurveyFormQRCode = payload;
        }


        private Registration _household { get; set; }
        public Registration Household
        {
            get => _household;
            set
            {
                _household = value;
                this.OnPropertyChanged();
            }
        }
    }
}
