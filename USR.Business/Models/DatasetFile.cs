namespace USR.Business.Models
{
    public class DatasetFile
    {
        [Display(Name = "File")]
        public int Id { get; set; }

        [Display(Name = "File Created By ")]
        public string CreatedById { get; set; }

        public ApplicationUser CreatedBy { get; set; }

        [Display(Name = "File Created On")]
        public DateTime CreatedOn { get; set; }


        public SystemCodeDetail CreationType { get; set; }

        [Display(Name = "File Category")]
        public int CategoryId { get; set; }

        [StringLength(64)]
        [Display(Name = "File Check Sum")]
        public string FileChecksum { get; set; }

        public ICollection<FileDownload> FileDownloads { get; set; }

        [StringLength(64)]
        [Display(Name = "File Password")]
        public string FilePassword { get; set; }

        [StringLength(128)]
        [Required]
        [Display(Name = "File path")]
        public string FilePath { get; set; }

        public bool? IsShared { get; set; } = false;

        public bool? IsDeleted { get; set; } = false;

        [Display(Name = "File Shared By ")]
        public string SharedById { get; set; }

        public ApplicationUser SharedBy { get; set; }

        [Display(Name = "File Shared On")]
        public DateTime? SharedOn { get; set; }

        [Display(Name = "File Name")]
        [StringLength(128)]
        [Required]
        public string Name { get; set; }

        public ApplicationUser TargetUser { get; set; }

        public string TargetUserId { get; set; }

        public SystemCodeDetail Type { get; set; }

        [Display(Name = "File Type")]
        public int TypeId { get; set; } 
    }
    public class FileDownload
    {
        public int Id { get; set; }
        [Display(Name = "File Downloaded By")]
        public string DownloadedById { get; set; }

        public ApplicationUser DownloadedBy { get; set; }

        [Display(Name = "File Downloaded On")]
        public DateTime DownloadedOn { get; set; }

        [StringLength(64)]
        [Display(Name = "File Check Sum")]
        public string FileChecksum { get; set; }

        public DatasetFile File { get; set; }

        [Display(Name = "File")]
        public int FileCreationId { get; set; }


    }
}

