using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Models
{
    public class QRCodeViewModel
    {
        public string TrackingNo { get; set; }
        public string SurveyFormId { get; set; }
        public int EnumeratorId { get; set; }
        public DateTime Timestamp { get; set; }

    }
}
