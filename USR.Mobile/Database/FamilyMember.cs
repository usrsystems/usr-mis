using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class FamilyMember
    {
        public string Name { get; set; }
        public List<FamilyMember> Children { get; set; } = new();
        public double X { get; set; }
        public double Y { get; set; }
    }
}