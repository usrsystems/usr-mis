using SQLite;
using System.Collections.Generic;

namespace USR.Mobile.Database
{
    public class SystemCodeDetail
    {


        [PrimaryKey, Unique]
        public int Id { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public int? OrderNo { get; set; }

        public int? amount { get; set; } = null;

        public int SystemCodeId { get; set; }

        [Ignore]
        public SystemCode SystemCode { get; set; }
       
    }
}