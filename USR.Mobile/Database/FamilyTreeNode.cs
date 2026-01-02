using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class FamilyTreeNode
    {
        public string Id { get; set; }
        public int HouseholdId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FourthName { get; set; }
        public string Name => $"{FirstName} {FourthName}".Trim();
        public string Role { get; set; } // e.g. "Parent", "Child", "Grandparent"
        public int RelationshipId { get; set; }
        public int? RelationshipToHeadId { get; set; }
        public int GenerationLevel { get; set; } = 0; // 0 for head, 1 for children, etc.
        public int GenderId { get; set; }
        public string Gender { get; set; } 
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; } = 80;
        public double Height { get; set; } = 80;
        public string RelationshipName { get; set; }

        public List<FamilyTreeNode> Children { get; set; } = new();
        public bool IsExpanded { get; set; }

        [JsonIgnore]
        public FamilyTreeNode? Parent { get; set; }

        public List<FamilyTreeNode> Parents  { get; set; } = new();
        
        public List<FamilyTreeNode> Spouses { get; set; } = new();
        public FamilyTreeNode Spouse { get; set; }
        public bool IsComplete { get; set; } = false;
        public bool IsStepParent { get; set; } = false;
        public bool IsHouseholdHead { get; set; } = false;
      
        public override string ToString()
        {
            return $"{Name} ({Role}) at ({X}, {Y})";
        }

    }

}
