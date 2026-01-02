using SQLite;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace USR.Mobile.Database
{
    public class SystemCode
    {

        [PrimaryKey, Unique]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }

        [Ignore]
        public ICollection<SystemCodeDetail> SystemCodeDetails { get; set; }
    }
}