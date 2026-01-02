using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class HouseholdFamilyTree
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int HouseholdId { get; set; }

        [Ignore]
        public Registration Household { get; set; }
        public string ParentUniqueId { get; set; }
        public string MemberUniqueId { get; set; }
        public string SpouseUniqueId { get; set; }
        public bool IsHouseholdHead { get; set; }
        public int RelationshipId { get; set; }
        public int? RelationshipToHeadId { get; set; } 
        public string RelationshipName { get; set; }
        public string RelationshipToHeadName { get; set; } 
        public int GenderId { get; set; }
        public bool IsComplete { get; set; } = false;

        [Ignore]
        public SystemCodeDetail Relationship { get; set; }
        public int? ParentId { get; set; } 
        public int? SpouseId { get; set; }
        public double Width { get; set; } = 80;
        public double Height { get; set; } = 80;
        public double X { get; set; }  
        public double Y { get; set; }

        [Ignore] 
        public FamilyTreeNode Parent { get; set; }

        [Ignore] 
        public List<FamilyTreeNode> Children { get; set; } = new();

        [Ignore] 
        public FamilyTreeNode Spouse { get; set; }
    }
}
