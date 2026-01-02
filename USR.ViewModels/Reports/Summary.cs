namespace  USR.ViewModels.Reports {
    public class Summary {

        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public int Count { get; set; }
    }
    public class SummaryDistricts
    {

        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public int Count { get; set; }
    }
    public class SummaryRegions
    {

        public string State { get; set; }
        public string Region { get; set; }
        public int Count { get; set; }
    }
    public class SummaryState
    {

        public string State { get; set; }
        public int Count { get; set; }
    }
}
