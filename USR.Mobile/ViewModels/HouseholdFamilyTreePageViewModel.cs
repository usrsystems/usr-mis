using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    public partial class HouseholdFamilyTreePageViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<FamilyTreeNode> _householdMembers = new();

        private ObservableRangeCollection<FamilyTreeNode> _familyTreeRoots = new();

        public event EventHandler TreeResetRequested;
        public Action<List<FamilyTreeNode>>? UpdateCanvasFamilyData { get; set; }
        public HouseholdFamilyTreePageViewModel(int registrationId=0)
        {
            Household =  App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());
            //rebuild the tree
            var allnodes = FamilyTreeHelper.RebuildFamilyTree(registrationId);
            FamilyTreeRoots.AddRange(allnodes);

        }

      
        [RelayCommand]
        private void RemoveTreeNode(string nodeId)
        {
            // Find the node to remove from the tree roots
            var nodeToRemove = FamilyTreeRoots.FirstOrDefault(n => n.Id == nodeId);

            if (nodeToRemove != null)
            {
                FamilyTreeRoots.Remove(nodeToRemove);
            }
            else
            {
                // Also look deeper if it's a child node
                foreach (var root in FamilyTreeRoots)
                {
                    var found = RemoveFromSubtree(root, nodeId);
                    if (found)
                        break;
                }
            }

            // Notify canvas to update
            UpdateCanvasFamilyData?.Invoke(FamilyTreeRoots.ToList());
        }

        private bool RemoveFromSubtree(FamilyTreeNode parent, string nodeId)
        {
            var child = parent.Children.FirstOrDefault(c => c.Id == nodeId);
            if (child != null)
            {
                parent.Children.Remove(child);
                return true;
            }

            foreach (var sub in parent.Children)
            {
                if (RemoveFromSubtree(sub, nodeId))
                    return true;
            }

            return false;
        }

        private Registration _household;
        public Registration Household
        {
            get => _household;
            set
            {
                if (_household != value)
                {
                    _household = value;
                    OnPropertyChanged(nameof(Registration));
                }
            }
        }

        public ObservableRangeCollection<FamilyTreeNode> LoadedHouseholdMembers
        {
            get => _householdMembers;
            set => SetProperty(ref _householdMembers, value);
        }

        public ObservableRangeCollection<FamilyTreeNode> FamilyTreeRoots
        {
            get => _familyTreeRoots;
            set => SetProperty(ref _familyTreeRoots, value);
        }

        [RelayCommand]
        private async Task SaveHouseholdTree()
        {
            var allNodes = GetAllNodesRecursive(FamilyTreeRoots.ToList());

            foreach (var node in allNodes)
            {
                var entry = new HouseholdFamilyTree
                {
                    HouseholdId = Household.Id,
                    RelationshipId = node.RelationshipId
                };

                await App.Database.CreateAsync(entry);
            }

            await Shell.Current.DisplayAlert("Success", "Family tree saved.", "OK");
        }

        private List<FamilyTreeNode> GetAllNodesRecursive(List<FamilyTreeNode> roots)
        {
            var list = new List<FamilyTreeNode>();
            foreach (var node in roots)
            {
                list.Add(node);
                list.AddRange(GetAllNodesRecursive(node.Children));
            }
            return list;
        }

        [RelayCommand]
        private async Task ResetHouseHoldTree()
        {
            bool confirm = await App.Current.MainPage.DisplayAlert("Reset Tree", "Are you sure you want to clear the entire tree?", "Yes", "No");
            if (!confirm) return;


            var allnodemembers = new List<FamilyTreeNode>();

            // Clear existing tree nodes from database for this household
            var allmembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString()).ToList();
            if (allmembers != null && allmembers.Any())
            {
                foreach (var member in allmembers)
                {
                    var node = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "MemberUniqueId", member.MemberUniqueId.ToString()).FirstOrDefault();
                    if (node != null)
                    {
                         App.Database.Delete(node);
                    }
                     App.Database.Delete(member);
                }
            }
             // Clear existing tree nodes from database for this household
            var allhouseholdnodes = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", Household.Id.ToString()).ToList();
                if (allhouseholdnodes != null && allhouseholdnodes.Any())
                {
                    foreach (var node in allhouseholdnodes)
                    {
                        App.Database.Delete(node);
                    }
                }
         

            FamilyTreeRoots.Clear();
            FamilyTreeRoots.AddRange(FamilyTreeHelper.RebuildFamilyTree(Household.Id));
            OnPropertyChanged(nameof(FamilyTreeRoots));


            await Shell.Current.GoToAsync($"../{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Household.Id}");
            
            //FamilyTreeEvents.RequestRefresh(Household.Id);
            ////Explicit redraw if you have reference to TreeCanvas
            //TreeResetRequested?.Invoke(this, EventArgs.Empty);  

            //// Send message to scroll to top-left or to the new node position
            //WeakReferenceMessenger.Default.Send(new ScrollToNodeMessage((0, 0)));
        }

        [RelayCommand]
        private async Task Displacement()
        {
            var reg = this.Household;
            await Shell.Current.GoToAsync($"{nameof(HouseholdRegistrationDisplacementPage)}?{nameof(HouseholdRegistrationDisplacementPage.RegistrationId)}={reg.Id}");
        }

        [RelayCommand]
        private async Task PreviousHome()
        {
            var reg = this.Household;
            await Shell.Current.GoToAsync($"{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={reg.Id}");
        }

        [RelayCommand]
        private async Task GoBackHome()
        {
            try
            {
                await Shell.Current.GoToAsync($"//{nameof(HomePage)}", true);
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                return;
            }
        }

        [RelayCommand]
        private async Task HouseholdQRCode()
        {
            try
            {
                await Shell.Current.GoToAsync($"/{nameof(HouseholdQRCodePage)}?{nameof(HouseholdQRCodePage.RegistrationId)}={Household.Id}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                return;
            }
        }

    }
}
