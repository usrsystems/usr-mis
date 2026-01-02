using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class Community
    {
        [PrimaryKey, Unique]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? DesignationId { get; set; }

        [Ignore]
        public SystemCodeDetail Designation { get; set; }
        public int DistrictId { get; set; }

        [Ignore]
        public District District { get; set; }
    }
}