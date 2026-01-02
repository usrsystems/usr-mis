namespace USR.Business.Views
{
    public class SystemCodeDetailView
    {
        public int Id { get; set; }

        [DisplayName("Parent")]
        public string ParentCode { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Name => Description;
        public int OrderNo { get; set; }
    }


}