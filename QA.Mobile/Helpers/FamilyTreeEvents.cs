using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QA.Mobile.Helpers
{
    public static class FamilyTreeEvents
    {
        public static event Action<int>? OnRefreshRequested;
        public static void RequestRefresh(int householdId)
            => OnRefreshRequested?.Invoke(householdId);
    }
}
