namespace USR.Business.Models
{
    public class HWSScore
    {

        public int Id { get; set; }

        public int HouseholdId { get; set; }
        public Household HouseHold { get; set; }

        public int HWSConstantId { get; set; }

        public HWSConstant HWSConstant { get; set; }

        public float Score { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Modified On")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Date Created"), DataType(DataType.Text)]

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? CreatedOn { get; set; }

    }
    public class ThirdPartyHWSScore
    {
        public int Id { get; set; }

        public int HouseholdId { get; set; }
        public ThirdPartyHousehold HouseHold { get; set; }

        public int HWSConstantId { get; set; }

        public HWSConstant HWSConstant { get; set; }

        public float Score { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Modified On")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Date Created"), DataType(DataType.Text)]

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? CreatedOn { get; set; }

    }
}
