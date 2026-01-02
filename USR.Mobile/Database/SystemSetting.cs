using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace USR.Mobile.Database
{
    public class SystemSetting
    {
        public int Id { get; set; }

        [Required]
        public string key { get; set; }

        [DataType(DataType.MultilineText), Required]
        public string Value { get; set; }
    }
}
