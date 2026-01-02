

using QA.Mobile.ViewModels;
using SQLite;
using System.Text;

namespace QA.Mobile.Database
{
    public class DeclinedRegistration
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string UniqueId { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
        public string FirstName { get; set; }

        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string OtherNames { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public int EnumerationAreaId { get; set; }

        public int? CommunityId { get; set; }

        public int? DeclineReasonId { get; set; }

        [Ignore]
        public Community Community { get; set; }

        public int EnumeratorId { get; set; }

        public string SurveyDate { get; set; }

        public int? NoOfMembers { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }


        public int? StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }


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
                builder.Append(ApplicantFullName);
                builder.Append(delimiter);
                builder.Append(Address);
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
