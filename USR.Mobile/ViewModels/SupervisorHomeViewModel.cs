using System.Linq;
using USR.Mobile.Interface;
using USR.Mobile.Database;

namespace USR.Mobile.ViewModels
{
    class SupervisorHomeViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;

        public SupervisorHomeViewModel(IApi api)
        {
            _api = api;

            var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Username", Settings.UserName.ToString()).FirstOrDefault();

            var districts = App.Database.GetTableRows<District>("District", "Id", Enumerator.DistrictId.ToString());

            AssignedDevices = App.Database.GetTable("EnumeratorDevice").Count;

            AssignedDistricts = districts.Count;

            RejectedHouseholds = App.Database.GetTable("Registration").Count;

            RejectedHouseholds = App.Database.GetTable("Registration").Count;

            HouseholdRegistered = App.Database.GetTable("Registration").Count;

            HouseholdPendingReviews = App.Database.GetTable("Registration").Count;

            HouseholdsMembers = App.Database.GetTable("RegistrationMember").Count;
        }
        private int _assignedDistricts;

        public int AssignedDistricts
        {
            get
            {
                return _assignedDistricts;
            }
            set
            {
                SetProperty(ref this._assignedDistricts, value, nameof(AssignedDistricts));
            }
        }


        private int _householdsmembers;

        public int HouseholdsMembers
        {
            get
            {
                return _householdsmembers;
            }
            set
            {
                SetProperty(ref this._householdsmembers, value, nameof(HouseholdsMembers));
            }
        }

        private int _assignedDevices;

        public int AssignedDevices
        {
            get
            {
                return _assignedDevices;
            }
            set
            {
                SetProperty(ref this._assignedDevices, value, nameof(AssignedDevices));
            }
        }

        private int _regions;

        public int AssignedRegions
        {
            get
            {
                return _regions;
            }
            set
            {
                SetProperty(ref this._regions, value, nameof(AssignedRegions));
            }
        }

        private int _approvedHouseholds;

        public int ApprovedHouseholds
        {
            get
            {
                return _approvedHouseholds;
            }
            set
            {
                SetProperty(ref this._approvedHouseholds, value, nameof(ApprovedHouseholds));
            }
        }

        private int _rejectedHouseholds;

        public int RejectedHouseholds
        {
            get
            {
                return _rejectedHouseholds;
            }
            set
            {
                SetProperty(ref this._rejectedHouseholds, value, nameof(RejectedHouseholds));
            }
        }
        private int _householdspendingReviews;

        public int HouseholdPendingReviews
        {
            get
            {
                return _householdspendingReviews;
            }
            set
            {
                SetProperty(ref this._householdspendingReviews, value, nameof(HouseholdPendingReviews));
            }
        }
        private int _householdsRegistered;

        public int HouseholdRegistered
        {
            get
            {
                return _householdsRegistered;
            }
            set
            {
                SetProperty(ref this._householdsRegistered, value, nameof(HouseholdRegistered));
            }
        }
        private int _towns;

        public int Towns
        {
            get
            {
                return _towns;
            }
            set
            {
                SetProperty(ref this._towns, value, nameof(Towns));
            }
        }
        private int _states;

        public int States
        {
            get
            {
                return _states;
            }
            set
            {
                SetProperty(ref this._states, value, nameof(States));
            }
        }
        private int _counties;

        public int Counties
        {
            get
            {
                return _counties;
            }
            set
            {
                SetProperty(ref this._counties, value, nameof(Counties));
            }
        }
        private int _locations;

        public int Locations
        {
            get
            {
                return _locations;
            }
            set
            {
                SetProperty(ref this._locations, value, nameof(Locations));
            }
        }

        private int _subLocations;

        public int SubLocations
        {
            get
            {
                return _subLocations;
            }
            set
            {
                SetProperty(ref this._subLocations, value, nameof(SubLocations));
            }
        }

        private int _programmes;

        public int Programmes
        {
            get
            {
                return _programmes;
            }
            set
            {
                SetProperty(ref this._programmes, value, nameof(Programmes));
            }
        }

        private int _listings;

        public int Listings
        {
            get
            {
                return _listings;
            }
            set
            {
                SetProperty(ref this._listings, value, nameof(Listings));
            }
        }

        private int _registrations;

        public int Registrations
        {
            get
            {
                return _registrations;
            }
            set
            {
                SetProperty(ref this._registrations, value, nameof(Registrations));
            }
        }

        private int _recertifications;

        public int Recertifications
        {
            get
            {
                return _recertifications;
            }
            set
            {
                SetProperty(ref this._recertifications, value, nameof(Recertifications));
            }
        }
    }
}