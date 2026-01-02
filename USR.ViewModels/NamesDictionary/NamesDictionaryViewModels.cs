using System.Data;

namespace USR.ViewModels.NamesDictionary
{


    public class RegistrationImportApprovalViewModel
    {
        public int ActionId { get; set; }
        public int Id { get; set; }
        public string Notes { get; set; }
    }
    public class NameImportError
    {
        public string Name { get; set; }
        public string Reasons { get; set; }
    }


    public class IdReasons
    {
        public int Id { get; set; }
        public string Reasons { get; set; }
    }
    public class GenericImportViewModel
    {


        public DataTable? DataValidations { get; set; }

        public string? Errors { get; set; }

        [Display(Name = "File Name")]
        public string FileName { get; set; }

        public string? FilePath { get; set; }

        [Display(Name = "# Id")]
        public int? Id { get; set; }

        public int Rows { get; set; }
        public DataTable? Table { get; set; }
        [Display(Name = "Upload File")]
        public string UploadFile { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        [Display(Name = "Required rows")]
        public int? RequiredRows { get; set; }

        public List<IdName> SummaryVm { get; set; }

        public MasterNameImport MasterNameImport { get; set; }
        public FeedbackUpdate FeedbackUpdate { get; set; }
    }


    public class MasterNameImportsViewModel : PagerFields
    {
        public int? Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public MasterNameImport MasterNameImport { get; set; }
        public IPagedList<MasterNameImport> MasterNameImports { get; set; }
        public MasterName MasterName { get; set; }
        public IPagedList<MasterName> MasterNames { get; set; }
        public ProposedMasterName ProposedMasterName { get; set; }
        public IPagedList<ProposedMasterName> ProposedMasterNames { get; set; }
    }

    public class MasterNameImportCreateViewModel
    {
        [Display(Name = "Description")]
        public string Notes { get; set; }

        [Display(Name = "Name")]
        public string Name { get; set; }


    }

}
