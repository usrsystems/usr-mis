using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using USR.Business;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class MigrationViewModel : PagerReportField
    {
        public int Id { get; set; }

        public int? StatusId { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }
        public WfpHousehold Household { get; set; }
        public WfpHouseholdMember Member { get; set; }

        public IPagedList<WfpHousehold> Households { get; set; }
        public List<WfpHouseholdMember> Members { get; set; }
        public IPagedList<ScopeDataImport> Imports { get; set; }
        public ScopeDataImport Import { get; set; }
        public IPagedList<MigrationViewModel> SummaryExceptions { get; set; }
        public IPagedList<CrfHouseholdMemberExceptionSummaryView> HouseholdMemberExceptions { get; set; }
        
        public IPagedList<CRFHouseholdExceptionSummaryView> HouseholdSummaryExceptions { get; set; }
        
        public MigrationViewModel SummaryException { get; set; }
        public string Data { get; set; }
        public string Exception { get; set; }
        public int RuleId { get; set; }
        public int AffectedRecords { get; set; }
        public int AffectedHouseholds { get; set; }
        public int TotalExceptions { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Clean { get; set; }
        public int FileTypeId { get; set; }


    }
    [LocalizedModel]
    public class MigrationV2ViewModel : PagerReportField
    {
        public int Id { get; set; }

        public int? StatusId { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }
        public CrfHousehold Household { get; set; }
        public CrfHouseholdMember Member { get; set; }

        public IPagedList<CrfHousehold> Households { get; set; }
        public List<CrfHouseholdMember> Members { get; set; }

        public IPagedList<ScopeDataImport> Imports { get; set; }
        public ScopeDataImport Import { get; set; }

    }
    public class MigrationImportViewModel
    {
        public DataTable Table { get; set; }
        public int Rows { get; set; }
        public string Errors { get; set; }
        public int Id { get; set; }
        [Required]
        public int FileTypeId { get; set; }
        public string FilePath { get; set; }
        
        [DisplayName("Or Specify Uploaded File Name")]
        public string FileName { get; set; }

        [DisplayName("Effective Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EffectiveDate { get; set; }
        [DisplayName("CRF Version")]
        public string CRFVersion { get; set; }
        public string Phase { get; set; }
    }
    public class PmtProgressVm : PagerReportField
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Total { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Remaining { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Done => Total - Remaining;
    }

}