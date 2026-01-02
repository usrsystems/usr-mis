using SQLite;
using System.Collections.Generic;

namespace USR.Mobile.Database
{
    public class Location
    {
        public string Code { get; set; }

        public string Name { get; set; }

        [PrimaryKey, Unique]
        public int Id { get; set; }

        [Ignore]
        public List<SubLocation> SubLocations { get; set; }
    }
}