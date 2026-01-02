using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;
using X.PagedList;
using DataType = System.ComponentModel.DataAnnotations.DataType;

namespace USR.ViewModels
{
    [LocalizedModel]
    public class AuditTrailListViewModel
    {
        public IPagedList<AuditTrail> AuditTrails { get; set; }
        public AuditTrail AuditTrail { get; set; }

        [DisplayName("User")]
        public string UserId { get; set; }
        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Change Type")]
        public string ChangeType { get; set; }

        [DisplayName("Table Name")]
        public string TableName { get; set; }
        public string Module { get; set; }

        [DataType(DataType.Text)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Text)]
        public DateTime? EndDate { get; set; }

        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }

    public class TableViewModel
    {
        public string TableName { get; set; }
    }

    public class ChangeTypeViewModel
    {
        public string ChangeType { get; set; }
    }
}