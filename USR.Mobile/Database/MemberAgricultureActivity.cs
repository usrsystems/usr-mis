using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class MemberAgricultureActivity
    {
        [PrimaryKey, AutoIncrement] 
        public int Id { get; set; }
        public int HouseholdMemberId { get; set; }
        [Ignore]
        public RegistrationMember HouseholdMember { get; set; }
        public int AgricultureActivityId { get; set; }
        [Ignore]
        public SystemCodeDetail AgricultureActivity { get; set; }
    }
}
