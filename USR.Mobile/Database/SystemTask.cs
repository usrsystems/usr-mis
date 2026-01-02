using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace USR.Mobile.Database
{
    public class SystemTask
    {
        [PrimaryKey]
        public int Id { get; set; }

        [DisplayName("Parent")]
        public int? ParentId { get; set; }

        [DisplayName("Task Name")]
        public string Name { get; set; }

        public SystemTask Parent { get; set; }

        [ForeignKey("ParentId")]
        public ICollection<SystemTask> Children { get; set; }

        public int? Order { get; set; }
    }
}
