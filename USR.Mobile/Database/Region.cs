using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class Regions
    {

        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string OtherName { get; set; }
        public int? StateId { get; set; }

        [Ignore]
        public State State { get; set; }
    }
}
