using SQLite;
using System.Text.Json.Serialization;

namespace USR.Mobile.Database
{
    public class RegistrationMemberDisability
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }

        public int MemberId { get; set; }

        [Ignore]
        public RegistrationMember Member { get; set; }

        public int DisabilityTypeId { get; set; }


        [Ignore]
        public SystemCodeDetail DisabilityType { get; set; }
    }
}