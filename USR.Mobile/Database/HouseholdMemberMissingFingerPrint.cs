using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class HouseholdMemberMissingFingerPrint
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }
        public int? HouseholdMemberId { get; set; }
        public int? RespondentHouseholdId { get; set; }
        public int ReasonId { get; set; }
        private SystemCodeDetail _selectedFingerMissingReason { get; set; }

        [Ignore]
        public SystemCodeDetail SelectedFingerMissingReason
        {
            get => _selectedFingerMissingReason;
            set
            {
                _selectedFingerMissingReason = value;
            }
        }
    }
}
