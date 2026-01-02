using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    public class SystemCode
    {
        public int Id { get; set; }

        public string Code { get; set; }

        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [JsonIgnore]
        public ICollection<SystemCodeDetail> SystemCodeDetails { get; set; }
    }
    [LocalizedModel]
    public class SystemCodeDetail
    {
        public int Id { get; set; }

        [DisplayName("Parent")]
        public int SystemCodeId { get; set; }

        [DisplayName("System Code.")]
        public string Code { get; set; }

        [DisplayName("English Description")]
        public string Description { get; set; }

        [DisplayName("Order No.")]
        public int? OrderNo { get; set; }
        public SystemCode SystemCode { get; set; }


        [DisplayName("Somali Description")]
        public string SomaliDescription { get; set; }

    }

    public class SystemSetting
    {
        public int Id { get; set; }

        [DisplayName("Key"),Required]
        public string key { get; set; }

        [DataType(DataType.MultilineText), Required]
        public string Value { get; set; }

        [DisplayName("Minimum Value")]
        public string MinValue { get; set; }

        [DisplayName("Maximum Value")]
        public string MaxValue { get; set; }

    }

    public class SystemTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DisplayName("Parent")]
        public int? ParentId { get; set; }

        [DisplayName("Task Name")]
        public string Name { get; set; }
        [Ignore]
        public SystemTask Parent { get; set; }

        [ForeignKey("ParentId")]
        public ICollection<SystemTask> Children { get; set; }

        public int? Order { get; set; }
    }

    [LocalizedModel]
    public class DataValidationRule
    {
        public int Id { get; set; }

        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [DisplayName("Type")] /*1. Households,  2. Members*/
        public int TypeId { get; set; }
    }

    [LocalizedModel]
    public class DataValidationException
    {
        public int Id { get; set; }

        [DisplayName("Rule")]
        public int DataValidationRuleId { get; set; }
        public DataValidationRule DataValidationRule { get; set; }

        [DisplayName("Household")]
        public int? CrfHouseholdId { get; set; }
        public CrfHousehold CrfHousehold { get; set; }

        [DisplayName("Household Member")]
        public int? CrfHouseholdMemberId { get; set; }
        public CrfHouseholdMember CrfHouseholdMember { get; set; }

        public string ExceptionValue { get; set; }
        
    }
}