using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Grievances
{
    [LocalizedModel]
    public class ConsentViewModel

    {
        public int? Id { get; set; }
        [DisplayName("Claimant Contact Method")]
        public int? GrievanceCommunicationModeId { get; set; }
        public SystemCodeDetail GrievanceCommunicationMode { get; set; }
        public string Consent { get;set; }
    }
}
