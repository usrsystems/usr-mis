namespace USR.Business.Models
{
    public class PartnerProgramme : ModifyFields
    {
        [DisplayName("No")]
        public int Id { get; set; }

        [DisplayName("Programme Code")]
        public string Code { get; set; }

        [DisplayName("Programme Name")]
        public string Name { get; set; }

        [DisplayName("Beneficiary Type")]
        public int BeneficiaryTypeId { get; set; }
        public SystemCodeDetail BeneficiaryType { get; set; }

        [DisplayName("Benefit Type")]
        public int BenefitTypeId { get; set; }
        public SystemCodeDetail BenefitType { get; set; }

        [DisplayName("Exit Reason")]
        public int ExitReasonId { get; set; }
        public SystemCodeDetail ExitReason { get; set; }

        [DisplayName("Payment Frequency")]
        public int PaymentFrequencyId { get; set; }
        public SystemCodeDetail PaymentFrequency { get; set; }


        [DisplayName("Partner Name")]
        public int PartnerId { get; set; }
        public Partner Partner { get; set; }
    }
}