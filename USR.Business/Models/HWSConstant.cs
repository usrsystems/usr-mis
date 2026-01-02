namespace USR.Business.Models
{
    public class HWSConstant:ModifyFields
    {

        public int Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }


        [DisplayName("Model Name")]
        public int PMTParameterId { get; set; } 

        public SystemCodeDetail PMTParameter { get; set; }

  
    }
}
