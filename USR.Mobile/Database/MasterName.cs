using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class MasterName
    {
        [PrimaryKey, Unique,AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public int? GenderId { get; set; }

        [Ignore]
        public SystemCodeDetail Gender { get; set; }
        public bool IsActive { get; set; }
        public int? ParentId { get; set; }
    }
}
