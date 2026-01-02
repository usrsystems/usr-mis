using MvvmHelpers;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class HouseholdApprovalEntry: INotifyPropertyChanged
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public int? EnumeratorId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int RejectionReasonId { get; set; }
        public string Comments { get; set; }
        [Ignore]
        public SystemCodeDetail  RejectionReason { get; set; }
        public int SupervisorId { get; set; }
        public int? RejectionResponseId { get; set; }
        public DateTime ResponseDate { get; set; }



        private SystemCodeDetail _selectedReason;
        [Ignore]
        public SystemCodeDetail SelectedReason
        {
            get => _selectedReason;
            set
            {
                if (_selectedReason != value)
                {
                    _selectedReason = value;
                    RejectionResponseId = _selectedReason?.Id;
                    OnPropertyChanged(nameof(SelectedReason));
                }
            }
        }

        [Ignore]
        public ObservableCollection<SystemCodeDetail> LoadedRejectionReasons { get; set; } = new();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
