using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace  USR.ViewModels.Registration
{
    public class EnumeratorStatsViewModel
    {

        [DisplayName("Enumerator Username")] 
        public string UserName { get; set; }
        [DisplayName("Enumerator Name")] 
        public string FullName { get; set; }

        [DisplayName("Enumeration Area")]
        public string EnumerationAreaName { get; set; }
        [DisplayName("No. of Households Registered")]
        public int Count { get; set; }

        [DisplayName("Number of failed validation checks")]
        public int? Failed { get; set; }

        [DisplayFormat(DataFormatString = "{0:##0}")]
        [DisplayName("Average Number of Households Per Day")]
        public double Average => Count / Days;

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? Date { get; set; }
        [DisplayName("No. of Days")]
        public int Days { get; set; }

        [DisplayName("Average time is taken to register a household")]
        [DisplayFormat(DataFormatString = "{0:hh\\:mm\\:ss}")]
        public TimeSpan TimeSpan { get; set; }
    }

    public class EnumeratorHouseholdsStatsViewModel
    {

        [DisplayName("Enumerator Username")]
        public string UserName { get; set; }
        [DisplayName("Enumerator Name")]
        public string FullName { get; set; }

        [DisplayName("No. of Households registered")]
        public int TotalHouseholds { get; set; }

        [DisplayName("Number of failed validation checks")]
        public int? Failed { get; set; }

        [DisplayFormat(DataFormatString = "{0:##0}")]
        [DisplayName("Average number of households registered (Minutes)")]
        public double? AverageHousehldsPerMinutes { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? Date { get; set; }


        [DisplayFormat(DataFormatString = "{0:##0}")]
        [DisplayName("Average number of households registered (Per Day)")]
        public double? AverageHouseholdsPerDay { get; set; }

        [DisplayName("Total Time Taken in Minutes")]
        public double? TotalMinutes { get; set; }

        public int? NumberOfDays { get; set; }
    }
}
