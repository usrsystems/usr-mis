namespace USR.Business.Models
{
    public class HWSWeight
    {
        public int Id { get; set; }

        [DisplayName("Constant")]
        [Required]
        public int HWSConstantId { get; set; }

        [DisplayName("Model")]
        [Required]
        public int CategoryId { get; set; } 
        public SystemCodeDetail Category { get; set; }
              
        public HWSConstant HWSConstant { get; set; }

        [DisplayName("Weight")]
        public float Weight { get; set; }

    }
}
