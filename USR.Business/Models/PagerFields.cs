namespace USR.Business.Models
{
    public class PagerFields
    {
        [DisplayName("Page")]
        public int? Page { get; set; }
        [DisplayName("Page Size")]
        public int? PageSize { get; set; }
        public string ExportOption { get; set; } = "List";
    }


    public class PaginationFields
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }

    }

    public class IdName
    {
        public int Id { get; set; }

        [Display(Name = "Name")]
        public string Name { get; set; }
    }

    public class IdNameCode : IdName
    {
        [Display(Name = "Code")]
        public string Code { get; set; }
    }

    public class FileValidateModel
    {
        public string Reason { get; set; }
        public bool State { get; set; }

    }
    public class FileViewModel
    {
        public string Path { get; set; }
        public string Filename { get; set; }

    }
}
