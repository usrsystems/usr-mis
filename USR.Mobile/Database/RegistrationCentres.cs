using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class RegistrationCentres
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? SupervisorId { get; set; }
        public int? DistrictId { get; set; }
        public bool IsActive { get; set; }
        public int? StateId { get; set; }
        public int? CommunityId { get; set; }
    }
}
