using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class Roles
    {
        [PrimaryKey, Unique]
        public string Id { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
    }
}
