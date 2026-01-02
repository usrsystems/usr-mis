namespace USR.Business.Model
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class PrepayrollInvalidId
    {
        [Display(Name = "Is Actioned")]
        public bool Actioned { get; set; }

        [Display(Name = "Actioned Approved By")]
        public string ActionedApvBy { get; set; }

        [ForeignKey("ActionedApvBy")]
        public ApplicationUser ActionedApvByUser { get; set; }

        [Display(Name = "Actioned Approved On")]
        public DateTime? ActionedApvOn { get; set; }

        [Display(Name = "Actioned By")]
        public string ActionedBy { get; set; }

        [ForeignKey("ActionedBy")]
        public ApplicationUser ActionedByUser { get; set; }

        [Display(Name = "Actioned On")]
        public DateTime? ActionedOn { get; set; }

        [ForeignKey("ExceptionTypeId")]
        //[Key, Column(Order = 5)]
        public SystemCodeDetail ExceptionType { get; set; }

        public int ExceptionTypeId { get; set; }

      //  [Key, Column(Order = 3)]
        [Display(Name = "House Hold")]
        public int HouseholdId { get; set; }

        [ForeignKey("HouseholdId")]
        public Household Household { get; set; }

        [StringLength(128)]
        [Required]
        public string Notes { get; set; }

        public PaymentCycle PaymentCycle { get; set; }

        public PaymentCycleDetail PaymentCycleDetail { get; set; }

        [Display(Name = "Payment Cycle")]
       // [Key, Column(Order = 1)]
        public int PaymentCycleId { get; set; }

        public HouseholdMember HouseholdMember { get; set; }

     //   [Key, Column(Order = 4)]
        [Display(Name = "Person Id")]
        public int HouseholdMemberId { get; set; }

        public Programme Programme { get; set; }

      //  [Key, Column(Order = 2)]
        [Display(Name = "Programme")]
        public int ProgrammeId { get; set; }

        public Payment Payment { get; set; }

        [ForeignKey("PaymentCycleId,ProgrammeId,HouseholdId")]
        public Prepayroll Prepayroll { get; set; }
    }
}