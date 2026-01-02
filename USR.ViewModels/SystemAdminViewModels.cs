namespace USR.ViewModels
{
    using System.ComponentModel;
    using USR.Business.Models;
    using X.PagedList;

    public class SystemTasksListViewModel : PagerFields
    {
        public IPagedList<SystemTask> SystemTasks { get; set; }
        public IPagedList<SystemSetting> SystemSettings { get; set; }
        public IPagedList<DataValidationRule> DataValidationRules { get; set; }

        public SystemTask SystemTask { get; set; }
        public SystemSetting SystemSetting { get; set; }
        public DataValidationRule DataValidationRule { get; set; }

        [DisplayName("System Code")]
        public string Code { get; set; }
        public string Name { get; set; }
        [DisplayName("Parent Code")]
        public string ParentCode { get; set; }
        public int? ParentId { get; set; }

        public IPagedList<SystemCode> SystemCodes { get; set; }
        public SystemCode SystemCode { get; set; }

        public IPagedList<SystemCodeDetail> SystemCodeDetails { get; set; }
        public SystemCodeDetail SystemCodeDetail { get; set; }



        public IPagedList<PartnerProgramme> PartnerProgrammes { get; set; }
        public PartnerProgramme PartnerProgramme { get; set; }

        public IPagedList<IDPCamp> IDPCamps { get; set; }

        public IDPCamp IDPCamp { get; set; }
        public IPagedList<HWSWeight> HWSWeights { get; set; }
        public HWSWeight HWSWeight { get; set; }

        public IPagedList<Community> Communities { get; set; }
        public Community Community { get; set; }

        public IPagedList<DataBreach> DataBreaches { get; set; }
        public DataBreach DataBreach { get; set; }



    }

    public class GeoMasterListViewModel : PagerFields
    {
        public string Name { get; set; }
        public IPagedList<State> States { get; set; }
        public State State { get; set; }

        public IPagedList<Region> Regions { get; set; }
        public Region Region { get; set; }

        public IPagedList<District> Districts { get; set; }
        public District District { get; set; }
        public IPagedList<County> Counties { get; set; }
        public County County { get; set; }

     

    }

    public class MasterNamesListViewModel : PagerFields
    {
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }

        [DisplayName("Sex")]
        public int GenderId { get; set; }
        public SystemCodeDetail Gender { get; set; }


        [DisplayName("Language")]
        public int LanguageId { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; }

        [DisplayName("Parent Name")]
        public int? ParentId { get; set; }
        public MasterName Parent { get; set; }
        public IPagedList<MasterName> MasterNames { get; set; }
        public MasterName MasterName { get; set; }

        public IPagedList<ProposedMasterName> ProposedMasterNames { get; set; }
        public ProposedMasterName ProposedMasterName { get; set; }

        [DisplayName("Created On")]
        public string CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedBy { get; set; }

    }
}
