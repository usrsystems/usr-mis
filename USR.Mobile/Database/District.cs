using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class District
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string OtherName { get; set; }

        public int RegionId { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string CreatedById { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}
