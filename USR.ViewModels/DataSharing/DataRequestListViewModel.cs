using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;
using X.PagedList;


namespace USR.ViewModels.DataSharing
{
    public class DataRequestListViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Partner Name"), DataType(DataType.Text)]
        public string PartnerName { get; set; }

        [DisplayName("Data Format"), DataType(DataType.Text)]
        public int? DataFormatId { get; set; }

        [DisplayName("Target Households"), DataType(DataType.Text)]
        public int? TargetHouseholds { get; set; }


        [DisplayName("Availlable Households"), DataType(DataType.Text)]
        public int? HouseholdsQueryResults { get; set; }

        [DisplayName("Status"), DataType(DataType.Text)]
        public int? StatusId { get; set; }
        public DataRequest DataRequest { get; set; }
        public IPagedList<DataRequest> DataRequests { get; set; }

        [DisplayName("Data Request Code"), DataType(DataType.Text)]
        public string DataRequestCode { get; set; }


        [DisplayName("Data Urgency")]
        public string DataUrgency { get; set; }

        [DisplayName("Exclude Previous Households")]
        public int ExcludePreviousHouseholdsId { get; set; }

    }
}
