using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace USR.Mobile.Database
{
    public class ProposedMasterName
    {
        [PrimaryKey, Unique,AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public int? StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }
        public DateTime? CreatedOn { get; set; }

        [DisplayName("Created By")]
        public int CreatedById { get; set; }

        [Ignore]
        public Enumerator CreatedBy { get; set; }

        [DisplayName("Date Approved")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }
    }
}
