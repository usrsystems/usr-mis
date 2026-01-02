
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class VerificationVisit
    {

        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public int RegistrationPeriodId { get; set; }

        public int? Households { get; set; }

        public int? Captured { get; set; }

        public int DistrictId { get; set; }

        [Ignore]
        public District District { get; set; }

        public int? RegionId { get; set; }

        [Ignore]
        public Regions Region { get; set; }

        public int? StateId { get; set; }

        [Ignore]
        public State State { get; set; }

        public string Notes { get; set; }

        public int? StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }

        public int VerificationTypeId { get; set; }

        [Ignore]
        public SystemCodeDetail VerificationType { get; set; }
    }
}
