using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    public class LocalizationResource 
    {
        [Column("Id")]
        public int Id { get; set; }
        [Column("ResourceKey")]
        public string ResourceKey { get; set; }
        public ICollection<LocalizationResourceTranslation> Translations { get; set; }

    }
    public class LocalizationResourceTranslation
    {
        [Column("Id")]
        public int Id { get; set; }
        [Column("ResourceId")]
        public int ResourceId { get; set; }
        public LocalizationResource Resource { get; set; }
        [Column("Language")]
        public string Language { get; set; }
        [Column("Value")]
        public string Value { get; set; }
    }
}