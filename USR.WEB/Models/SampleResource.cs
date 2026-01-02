using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Abstractions;

namespace USR.Web.Models
{
    [LocalizedResource]
    public class SampleResources
    {
        public static string SomeCommonText => "Hello World!";
        public string PageHeader => "Awaiting Review";
        public string AwaitingReview => "Awaiting Review";
        public string AR => "Awaiting Review";
    }
}
