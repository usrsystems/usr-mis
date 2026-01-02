using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using USR.Mobile.Database;
using USR.Mobile.Interface;

namespace USR.Mobile.ViewModels
{
    public class MyProfileViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;

        public ObservableRangeCollection<EnumerationAreaCommunity> EnumerationAreaCommunities { get; } = new();

        public MyProfileViewModel(IApi api)
        {
            _api = api;

            GetEnumeratorProfile();
        }

        private ObservableCollection<EnumerationAreaCommunity> GetEnumerationAreas()
        {
            var allcommunities = new ObservableCollection<EnumerationAreaCommunity>();
            try
            {
                var communities = App.Database.GetTableRows<EnumerationAreaCommunity>("EnumerationAreaCommunity").ToList();
                if (communities != null)
                {
                    foreach (var item in communities)
                    {
                        var castItem = (EnumerationAreaCommunity)item;
                        castItem.TotalHouseholdsRegistered = App.Database.GetTableRows<Registration>("Registration", "CommunityId", castItem.CommunityId.ToString()).ToList().Count;
                        castItem.Community = App.Database.GetTableRow<Community>("Community", "Id", castItem.CommunityId.ToString());
                        allcommunities.Add(castItem);
                    }
                }

                return allcommunities;
            }
            catch (Exception e)
            {
                var error = e.Message;

                return allcommunities;
            }
        }
        public async void GetEnumeratorProfile()
        {
             Enumerator = (Enumerator) App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());
            if (Enumerator != null)
            {
                EnumeratorName = Enumerator.FullName;
                if (Enumerator.SupervisorId != null  && Enumerator.SupervisorId > 0)
                {
                    EnumeratorSupervisor = (Enumerator)App.Database.GetTableRow("Enumerator", "Id", Enumerator.SupervisorId.ToString());
                }

                AssignedDistrict = (District)App.Database.GetTableRow("District", "Id", Enumerator.DistrictId.ToString());
                AssignedState = (State)App.Database.GetTableRow("State", "Id", Enumerator.StateId.ToString());
            }

           
        }


        private string _lastSupervisorSynceDate;

        public string LastSupervisorSynceDate
        {
            get => _lastSupervisorSynceDate;
            set => SetProperty(ref _lastSupervisorSynceDate, value);
        }

        private string _enumeratorName;

        public string EnumeratorName
        {
            get => _enumeratorName;
            set => SetProperty(ref _enumeratorName, value);
        }

        private Enumerator _enumerator;

        public Enumerator Enumerator
        {
            get => _enumerator;
            set => SetProperty(ref _enumerator, value);
        }

        private Enumerator _supervisor;

        public Enumerator EnumeratorSupervisor
        {
            get => _supervisor;
            set => SetProperty(ref _supervisor, value);
        }

       
        private District _district;

        public new District AssignedDistrict
        {
            get { return _district; }
            set { SetProperty(ref _district, value); }
        }

        private State _state;

        public State AssignedState
        {
            get { return _state; }
            set { SetProperty(ref _state, value); }
        }
    }
}
