using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class SystemSettings
    {
        [PrimaryKey, Unique,AutoIncrement]
        public int Id { get; set; }

        public string key { get; set; }

        public string Value { get; set; }

    }
}
