using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class EnumeratorShadowingCheckListView
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }

        public string FullName => $"{FirstName} {LastName} {MiddleName}";

        public string IdNumber { get; set; }

        public string UserName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public int TotalShadowing { get; set; }

        public int PartnerId { get; set; }
        public string PartnerType{ get; set; }
    }
}
