using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
   public class Village
    {

        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public int TownId { get; set; }

        public DateTime? CreatedOn { get; set; }

        public String CreatedById { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}
