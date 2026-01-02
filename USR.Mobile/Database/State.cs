using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
   public class State
    {

        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
