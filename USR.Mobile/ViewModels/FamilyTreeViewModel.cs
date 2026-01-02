using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.ViewModels
{
    public class FamilyTreeViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<FamilyMember> FamilyMembers { get; set; } = new();

        public FamilyTreeViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            var john = new FamilyMember { Name = "John", X = 300, Y = 50 };
            var mary = new FamilyMember { Name = "Mary", X = 150, Y = 150 };
            var mike = new FamilyMember { Name = "Mike", X = 450, Y = 150 };
            var alice = new FamilyMember { Name = "Alice", X = 100, Y = 250 };
            var bob = new FamilyMember { Name = "Bob", X = 200, Y = 250 };
            var jack = new FamilyMember { Name = "Jack", X = 450, Y = 250 };

            mary.Children.Add(alice);
            mary.Children.Add(bob);
            mike.Children.Add(jack);

            john.Children.Add(mary);
            john.Children.Add(mike);

            FamilyMembers.Add(john);
            FamilyMembers.Add(mary);
            FamilyMembers.Add(mike);
            FamilyMembers.Add(alice);
            FamilyMembers.Add(bob);
            FamilyMembers.Add(jack);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}