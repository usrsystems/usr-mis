using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class HouseholdRejectedQuestion
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
