using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class SystemTasks
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string ParentId { get; set; }
        public string Name { get; set; }
        public string Order { get; set; }
    }
}
