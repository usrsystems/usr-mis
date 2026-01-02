using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.Services
{
    public static class FamilyRelationshipService
    {
        public static string GetRelationship(FamilyMember source, FamilyMember target, IList<FamilyMember> members)
        {
            //if (source.Id == target.Id)
            //    return "Self";

            //if (target.Id == source.ParentId)
            //    return target.Gender == "Male" ? "Father" : "Mother";

            //if (source.Id == target.ParentId)
            //    return target.Gender == "Male" ? "Son" : "Daughter";

            //var sourceParent = members.FirstOrDefault(m => m.Id == source.ParentId);
            //var targetParent = members.FirstOrDefault(m => m.Id == target.ParentId);

            //if (sourceParent != null && sourceParent.Id == targetParent?.Id)
            //    return target.Gender == "Male" ? "Brother" : "Sister";

            //var sourceGrandparent = members.FirstOrDefault(m => m.Id == sourceParent?.ParentId);
            //var targetGrandparent = members.FirstOrDefault(m => m.Id == targetParent?.ParentId);

            //if (sourceGrandparent != null && sourceGrandparent.Id == targetGrandparent?.Id)
            //    return "Cousin";

            return "Unrelated";
        }
    }
}
