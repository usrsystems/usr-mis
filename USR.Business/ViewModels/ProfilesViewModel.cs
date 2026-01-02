using System.Collections.Generic;
using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels
{
    [LocalizedModel]
    public class ProfilesViewModel
    {
        public ICollection<SystemTask> SystemTasks { get; set; }
        public int[] Ids { get; set; }

        [DisplayName("User Groups")]
        public string RoleId { get; set; }

        public ICollection<int> RoleProfileIds { get; set; }
    }
}