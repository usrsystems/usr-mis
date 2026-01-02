using Newtonsoft.Json;
using Svg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.Helpers
{
    public class FamilyTreeHelper
    {
        public static List<FamilyTreeNode> RebuildFamilyTree(int householdId)
        {
            // Step 0: Load saved nodes for this household
            var savedNodes = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", householdId.ToString());

            var nodeLookup = new Dictionary<string, FamilyTreeNode>();

            // Step 1: Build node lookup
            foreach (var entry in savedNodes)
            {
                var member = App.Database.GetTableRow<RegistrationMember>("RegistrationMember", "MemberUniqueId", entry.MemberUniqueId.ToString());

                if (member == null)
                {
                    // Guardians
                    member = new RegistrationMember();
                    var household = App.Database.GetTableRow<Registration>("Registration", "Id", entry.HouseholdId.ToString());
                    member.FirstName = household.FirstName;
                    member.MiddleName = household.MiddleName;
                    member.LastName = household.LastName;
                    member.OtherNames = household.OtherNames;
                }

                var relationship = entry.RelationshipId != null
                    ? App.Database.SystemCodeDetailGetById((int)entry.RelationshipId)
                    : null;

                var gender = entry.GenderId != null
                    ? App.Database.SystemCodeDetailGetById((int)entry.GenderId)
                    : null;


                var node = new FamilyTreeNode
                {
                    Id = entry.MemberUniqueId,
                    HouseholdId = entry.HouseholdId,
                    RelationshipId = entry.RelationshipId,
                    IsHouseholdHead = entry.IsHouseholdHead,
                    IsComplete = entry.IsComplete,
                    X = entry.X,
                    Y = entry.Y,
                    Width = entry.Width,
                    Height = entry.Height,
                    FirstName = member?.FirstName,
                    MiddleName = member?.MiddleName,
                    FourthName = member?.OtherNames,
                    LastName = member?.LastName,
                    GenderId = entry.GenderId,
                    Gender = gender?.Code ?? "Male",
                    RelationshipName = relationship?.Code ?? "",
                    Children = new List<FamilyTreeNode>(),
                    Spouses = new List<FamilyTreeNode>()
                };
                nodeLookup[node.Id] = node;
            }


            var roots = new List<FamilyTreeNode>();

            // Step 2: Link relationships
            foreach (var entry in savedNodes)
            {
                var relationship = entry.RelationshipId != null ? App.Database.SystemCodeDetailGetById((int)entry.RelationshipId) : null;

                var node = nodeLookup[entry.MemberUniqueId];

                // Parent relationship
                if (!string.IsNullOrEmpty(entry.ParentUniqueId) && nodeLookup.ContainsKey(entry.ParentUniqueId)
                && relationship != null && relationship != null && !IsSiblingRelation(relationship.Code))
                {
                    var parent = nodeLookup[entry.ParentUniqueId];
                    node.Parent = parent;

                    if (!parent.Children.Contains(node))
                        parent.Children.Add(node);
                }
                else if (relationship.Code != "Wife or husband" && (node.IsHouseholdHead || string.IsNullOrEmpty(entry.ParentUniqueId)))
                {
                    if (!roots.Contains(node))
                        roots.Add(node);
                }
                else if (!string.IsNullOrEmpty(entry.ParentUniqueId) && nodeLookup.ContainsKey(entry.ParentUniqueId) && relationship != null
                 && IsSiblingRelation(relationship.Code))
                {
                    var parent = nodeLookup[entry.ParentUniqueId];
                    node.Parent = parent;

                    if (!parent.Children.Contains(node))
                        parent.Children.Add(node);

                    //var parent = nodeLookup[entry.ParentUniqueId];

                    //if (!node.Spouses.Contains(parent))
                    //    node.Spouses.Add(parent);

                    //if (!parent.Spouses.Contains(node)) 
                    //    parent.Spouses.Add(node);

                    //node.Parent = parent.Parent; 
                }

                // Spouse relationship
                if (!string.IsNullOrEmpty(entry.SpouseUniqueId) && nodeLookup.ContainsKey(entry.SpouseUniqueId))
                {
                    var spouse = nodeLookup[entry.SpouseUniqueId];

                    if (!node.Spouses.Contains(spouse))
                        node.Spouses.Add(spouse);

                    if (!spouse.Spouses.Contains(node))
                        spouse.Spouses.Add(node);

                    spouse.Parent = node.Parent;
                }
            }


            var allNodes = roots.SelectMany(r => GetAllNodesSafe(r, new HashSet<string>())).ToList();
            // Find the head node anywhere in the tree
            var headNode = allNodes.FirstOrDefault(x => x.IsHouseholdHead);
            if (headNode != null)
            {
                foreach (var node in allNodes) // flatten tree
                {
                    var relationshipCode = GetRelationshipToHead(node, headNode);
                    var relationshipDetails = App.Database.SystemCodeDetailGetByCode(relationshipCode);
                    if (relationshipDetails != null)
                    {
                        node.RelationshipToHeadId = relationshipDetails.Id;
                        //update the meber table
                        var member = App.Database.GetTableRow<RegistrationMember>("RegistrationMember", "MemberUniqueId", node.Id);
                        if (member != null)
                        {
                            member.RelationshipToHeadId = relationshipDetails.Id;
                            App.Database.Update(member);
                        }
                    }
                }
            }
            return roots;
        }

        private static bool IsSiblingRelation(string code)
        {
            return code == "Brother or sister" || code == "StepSisterBrother" || code == "Brother or sister in law";
        }

        private static IEnumerable<FamilyTreeNode> GetAllNodesSafe(FamilyTreeNode node, HashSet<string> visited)
        {
            if (node == null || visited.Contains(node.Id)) yield break;

            visited.Add(node.Id);
            yield return node;

            foreach (var child in node.Children)
                foreach (var n in GetAllNodesSafe(child, visited))
                    yield return n;

            foreach (var spouse in node.Spouses)
                foreach (var n in GetAllNodesSafe(spouse, visited))
                    yield return n;
        }


        public static string GetRelationshipToHead(FamilyTreeNode node, FamilyTreeNode head)
        {
            // If the node is the head
            if (node == head)
                return "Self";

            if (node.RelationshipId != null)
            {
                // Get relationship detail from DB
                var relationship = App.Database.SystemCodeDetailGetById((int)node.RelationshipId);

                // Servant
                if (node.RelationshipId == relationship.Id && relationship.Code == "Servant")
                    return "Servant";

                // Guardian
                if (node.RelationshipId == relationship.Id && relationship.Code == "Guardian")
                    return "Guardian";

                // Direct spouse
                if (node.Spouses.Contains(head))
                    return "Wife or husband";

                // Direct child
                if (node.Parent == head)
                {
                    if (node.RelationshipId == relationship.Id && relationship.Code == "StepSonDaughter")
                        return "StepSonDaughter";
                    else
                        return "Son or daughter";
                }

                // Parent
                if (head.Parent == node)
                {
                    if (node.RelationshipId == relationship.Id && relationship.Code == "StepMotherFather")
                        return "StepMotherFather";
                    else
                        return "Father or mother";
                }

                var path = new List<FamilyTreeNode>();
                var temp = node.Parent;
                while (temp != null)
                {
                    path.Add(temp);
                    temp = temp.Parent;
                }

                // Grandchild (child of child)
                if (path.Count == 3 && node.Parent?.Parent == head)
                    return "Grandson or granddaughter";

                // Grandparent
                if (path.Count == 3 && head.Parent?.Parent == node)
                    return "Grandfather or grandmother";

                // Sibling (same parent)
                if (head.Parent != null && node.Parent == head.Parent)
                {
                    if (node.RelationshipId == relationship.Id && relationship.Code == "StepSisterBrother")
                        return "StepSisterBrother";
                    else
                        return "Brother or sister";
                }

                // Niece / Nephew (child of sibling)
                if (head.Parent != null && node.Parent?.Parent == head.Parent)
                    return "Niece or nephew";

                // Son/Daughter in law (spouse of child)
                if (node.Spouses.Any(s => head.Children.Contains(s)))
                    return "Son or daughter in law";

                // Brother/Sister in law (sibling’s spouse or spouse’s sibling)
                if ((node.Spouses.Any(s => s.Parent == head.Parent)) ||
                    (head.Spouses.Any() && node.Parent == head.Spouses.First().Parent))
                    return "Brother or sister in law";

                // Father/Mother in law (parent of spouse)
                if (head.Spouses.Any() && node == head.Spouses.First().Parent)
                    return "Father or mother in law";

                return "Other";
            }

            return "Other";
        }

        /// <summary>
        /// Recursively assign logical relationship to Head
        /// </summary>
        private static void AssignRelationshipToHead(FamilyTreeNode head, FamilyTreeNode current)
        {
            foreach (var child in current.Children)
            {
                // Build the path from head to this child
                var path = BuildPathToNode(head, child);

                // Map the path to a relationship
                var relationName = MapPathToRelationship(path);

                // Save relationship
                child.RelationshipName = relationName;
                child.RelationshipToHeadId = App.Database.SystemCodeDetailGetByCode(relationName)?.Id;

                // Recurse deeper
                AssignRelationshipToHead(head, child);
            }

            foreach (var spouse in current.Spouses)
            {
                var path = BuildPathToNode(head, spouse);

                var relationName = MapPathToRelationship(path);

                spouse.RelationshipName = relationName;
                spouse.RelationshipToHeadId = App.Database.SystemCodeDetailGetByCode(relationName)?.Id;

                AssignRelationshipToHead(head, spouse);
            }
        }

        /// <summary>
        /// Helper: Build the path from head to target node
        /// </summary>
        private static List<FamilyTreeNode> BuildPathToNode(FamilyTreeNode head, FamilyTreeNode node)
        {
            var path = new List<FamilyTreeNode>();
            var current = node;
            while (current != null)
            {
                path.Insert(0, current);
                if (current == head) break;
                current = current.Parent;
            }
            return path;
        }

        /// <summary>
        /// Maps a path of nodes to a relationship name
        /// </summary>
        private static string MapPathToRelationship(List<FamilyTreeNode> path)
        {
            if (path.Count < 2) return "Other";

            var head = path.First();
            var node = path.Last();

            if (node.RelationshipId != null)
            {
                // If the node has a specific relationship ID, use that first
                var relationship = App.Database.SystemCodeDetailGetById((int)node.RelationshipId);

                // Servant
                if (node.RelationshipId == relationship.Id && relationship.Code == "Servant")
                    return "Servant";

                // Direct spouse
                if (node.Spouses.Contains(head))
                    return "Wife or husband";

                // Direct child
                if (node.Parent == head)
                {
                    if (node.RelationshipId == relationship.Id && relationship.Code == "StepSonDaughter")
                    {
                        return "StepSonDaughter";
                    }
                    else
                    {
                        return "Son or daughter";
                    }
                }

                // Parent
                if (head.Parent == node)
                {
                    if (node.RelationshipId == relationship.Id && relationship.Code == "StepMotherFather")
                    {
                        return "StepMotherFather";
                    }
                    else
                    {
                        return "Father or mother";
                    }
                }

                // Grandchild (child of child)
                if (path.Count == 3 && node.Parent?.Parent == head)
                    return "Grandson or granddaughter";

                // Grandparent
                if (path.Count == 3 && head.Parent?.Parent == node)
                    return "Grandfather or grandmother";

                // Sibling (same parent)
                if (head.Parent != null && node.Parent == head.Parent)
                {
                    if (node.RelationshipId == relationship.Id && relationship.Code == "StepSisterBrother")
                    {
                        return "StepSisterBrother";
                    }
                    else
                    {
                        return "Brother or sister";
                    }
                }

                // Niece / Nephew (child of sibling)
                if (head.Parent != null && node.Parent?.Parent == head.Parent)
                    return "Niece or nephew";

                // Son/Daughter in law (spouse of child)
                if (node.Spouses.Any(s => head.Children.Contains(s)))
                    return "Son or daughter in law";

                // Brother/Sister in law (sibling’s spouse or spouse’s sibling)
                if ((node.Spouses.Any(s => s.Parent == head.Parent)) ||
                    (head.Spouses.Any() && node.Parent == head.Spouses.First().Parent))
                    return "Brother or sister in law";

                // Father/Mother in law (parent of spouse)
                if (head.Spouses.Any() && node == head.Spouses.First().Parent)
                    return "Father or mother in law";

                return "Other";
            }
            else
            {
                return null;
            }
        }

    }
}
