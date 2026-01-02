namespace USR.ViewModels.Reports.DataSharing {
    public class Detailed {
        public string Partner { get; set; }
        public string Created_On { get; set; }
        public string Data_Format { get; set; }
        public string Status { get; set; }


    }
    public class Summary {
        public string Partner { get; set; }
        public int Pending { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int Total { get; set; }
      

    }
}
