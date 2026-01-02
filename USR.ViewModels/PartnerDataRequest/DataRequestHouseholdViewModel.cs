using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.PartnerDataRequest
{
    public class DataRequestHouseholdViewModel : PagerFields
    {
        public int? Id { get; set; }
        public int? HouseholdId { get; set; }
        public Household Household { get; set; }

        [DisplayName("Data Request")]
        public int? DataRequestId { get; set; }
        public DataRequest DataRequest { get; set; }

        public IPagedList<DataRequestHousehold> DataRequestHouseholds { get; set; }

        public DataRequestHousehold DataRequestHousehold { get; set; }

        public IPagedList<DataRequestHousehold> SharedHouseholds { get; set; }


        [DisplayName("State")]
        public int? StateId { get; set; }


        [DisplayName("District")]
        public int? DistrictId { get; set; }


        [DisplayName("Region")]
        public int? RegionId { get; set; }


        [DisplayName("Community")]
        public int? CommunityId { get; set; }


        [DisplayName("SRN")]
        public string Srn { get; set; }

        [DisplayName("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [DisplayName("FirstName")]
        public string FirstName { get; set; }

        [DisplayName("MiddleName")]
        public string MiddleName { get; set; }

        [DisplayName("LastName")]
        public string LastName { get; set; }

        [DisplayName("FourthName")]
        public string FourthName { get; set; }

        [DisplayName("WelfareScore")]
        public string WelfareScore { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }

        [DisplayName("Date Requested")]
        public DateTime? DateRequested { get; set; }
    }
}
