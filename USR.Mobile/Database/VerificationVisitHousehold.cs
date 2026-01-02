
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class VerificationVisitHousehold
    {
        [PrimaryKey,Unique,AutoIncrement]
        public int Id { get; set; }

        public int VerificationVisitId { get; set; }

        [Ignore]
        public VerificationVisit VerificationVisit { get; set; }

        public int HouseholdId { get; set; }

        [Ignore]
        public Registration Household { get; set; }

        public int? VerifiedHouseholdId { get; set; }

        [Ignore]
        public Registration VerifiedHousehold { get; set; }

        public int StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }

        public int? EnumeratorId { get; set; }

        [Ignore]
        public Enumerator Enumerator { get; set; }

        public bool Reassigned { get; set; }

        public string Srn { get; set; }

        public string IdentityNumber { get; set; }

        public string Address { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string OtherNames { get; set; }

        public string ApplicantFullName => $"{FirstName} {LastName} {OtherNames}";

        public int? IsApplicantHeadId { get; set; }

        public string PhoneNumber { get; set; }

        public bool verified { get; set; }

        private const string delimiter = " ";

        private string haystack;

        [Newtonsoft.Json.JsonIgnore]
        public string Haystack
        {
            get
            {
                if (haystack != null)
                    return haystack;
                var builder = new StringBuilder();
                builder.Append(delimiter);
                builder.Append(Srn);
                builder.Append(delimiter);
                builder.Append(ApplicantFullName);
                builder.Append(delimiter);
                builder.Append(IdentityNumber);
                builder.Append(delimiter);
                builder.Append(Address);
                builder.Append(delimiter);
                builder.Append(PhoneNumber);
                builder.Append(delimiter);
                haystack = builder.ToString();
                return haystack;
            }
        }
    }
}
