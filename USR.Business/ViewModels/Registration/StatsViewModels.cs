using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Abstractions;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class EnumeratorStatsViewModel
    {

        [DisplayName("Enumerator Username")] public string UserName { get; set; }
        [DisplayName("Enumerator Name")] public string FullName { get; set; }

        [DisplayName("No. of Households registered")]
        public int Count { get; set; }

        [DisplayName("Number of failed validation checks")]
        public int? Failed { get; set; }

        [DisplayFormat(DataFormatString = "{0:##0}")]
        [DisplayName("Average number of households registered daily")]
        public double Average => Count / Days;

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? CreatedOn { get; set; }
        [DisplayName("No. of Days")]
        public int Days { get; set; }

        [DisplayName("Average time is taken to register a household")]
        [DisplayFormat(DataFormatString = "{0:hh\\:mm\\:ss}")]
        public TimeSpan TimeSpan { get; set; }
    }
}
