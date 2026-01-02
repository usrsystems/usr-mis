using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Account
{
    [LocalizedModel]
    public class RolesViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }


        [DisplayName("Access Level")]
        public int? AccessLevelId { get; set; }
        public SystemCodeDetail AccessLevel { get; set; }
    }
}