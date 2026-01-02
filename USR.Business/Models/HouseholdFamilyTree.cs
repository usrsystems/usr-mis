using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class HouseholdFamilyTree
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        public string ParentUniqueId { get; set; }
        public string MemberUniqueId { get; set; }
        public int RelationshipId { get; set; }
        public SystemCodeDetail Relationship { get; set; }
        public int? ParentId { get; set; }
        public string SpouseUniqueId { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class ThirdPartyHouseholdFamilyTree
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }
        public string ParentUniqueId { get; set; }
        public string MemberUniqueId { get; set; }
        public int RelationshipId { get; set; }
        public SystemCodeDetail Relationship { get; set; }
        public int? ParentId { get; set; }
        public string SpouseUniqueId { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }
}
