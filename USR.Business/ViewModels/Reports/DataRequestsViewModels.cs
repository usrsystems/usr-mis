using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Reports
{
    [LocalizedModel]
    public class DataRequestListViewModel:PagerReportField
    {
        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public Models.DataRequest DataRequest { get; set; }
        public IPagedList<Models.DataRequest> DataRequests { get; set; }

        public DataRequestSummaryViewModel Summary { get; set; }
        public List<DataRequestSummaryViewModel> SummaryData { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);
    }

    [LocalizedModel]
    public class DataRequestSummaryViewModel
    {
        [DisplayName("No. of Requests")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Count { get; set; }
        [DisplayName("Partner Name")]
        public string Name { get; set; }


      
    }

}