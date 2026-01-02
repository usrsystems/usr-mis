namespace USR.Business.Models
{
    [LocalizedModel]
    public class DataBreach : CloseFields
    { 
        public int Id { get; set; }
        [Display(Name = "What happened"), Required] 
        public string Description { get; set; }

        [Display(Name = "Scope of breach"), Required] 
        public string Scope { get; set; }

        [DisplayName("Where did it happen")]
        public string Location { get; set; }

        [Display(Name = "What were the causes of the breach"), Required]
        public int CauseId { get; set; }
        public SystemCodeDetail Cause { get; set; }

        [Display(Name = "The actions taken to mitigate the breach")] 
        public string ActionTaken { get; set; }


        [DisplayName("Timing of data subject notification")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? NotifiedOn { get; set; }

        [DisplayName("Method of data subject notification")]
        public int? NotificationMethodId { get; set; }
        public SystemCodeDetail NotificationMethod { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

    }
   
}