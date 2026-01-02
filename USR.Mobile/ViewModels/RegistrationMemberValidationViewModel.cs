using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using PhoneNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    public partial class RegistrationMemberValidationViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<SystemCodeDetail> Relationships = new();
        public ObservableRangeCollection<SystemCodeDetail> MaritalStatus = new();
        public ObservableRangeCollection<SystemCodeDetail> Gender = new();
        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new();
      
        private bool hasOtherRelationship;
        public RegistrationMemberValidationViewModel(int hhId)
        {
            if (hhId > 0)
            {
                Registration = App.Database.GetTableRow<Registration>("Registration", "Id", hhId.ToString());

            }

            //LoadIdentityTypes
            var identityType = App.Database.SystemCodeDetailsGetByCode("IDType");
            foreach (var item in identityType)
            {
                LoadedIdentityType.Add((SystemCodeDetail)item);
            }

            //LoadRelationship
            var relationship = App.Database.SystemCodeDetailsGetByCode("Relationship");
            foreach (var item in relationship)
            {
                LoadedRelationship.Add((SystemCodeDetail)item);
            }

            //LoadGender
            var allmemberGender = App.Database.SystemCodeDetailsGetByCode("Sex");
            foreach (var item in allmemberGender)
            {
                LoadedGender.Add((SystemCodeDetail)item);
            }

        }

     

        public ObservableRangeCollection<SystemCodeDetail> LoadedGender
        {
            get => Gender;
            set => SetProperty(ref Gender, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityType
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
        }


        public bool HasOtherRelationship
        {
            get { return hasOtherRelationship; }
            set { SetProperty(ref hasOtherRelationship, value); }
        }



        private SystemCodeDetail _selectedIdenityType;
        public SystemCodeDetail SelectedIdenityType
        {
            get => _selectedIdenityType;
            set
            {
                if (this._selectedIdenityType == value) return;
                this._selectedIdenityType = value;

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "National ID")
                {
                    IsNationalIdType = true;
                }
                else
                {
                    IsNationalIdType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "Passport")
                {
                    IsPassportNoType = true;
                }
                else
                {
                    IsPassportNoType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "DL")
                {
                    IsDrivingLicenseType = true;
                }
                else
                {
                    IsDrivingLicenseType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "BirthCertificate")
                {
                    IsBirthCertificateType = true;
                }
                else
                {
                    IsBirthCertificateType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "NONE")
                {
                    IsNoneIdentityType = true;
                }

                this.OnPropertyChanged();
            }
        }



        public bool _isNationalIdType;
        public bool IsNationalIdType
        {
            get => _isNationalIdType;
            set { SetProperty(ref _isNationalIdType, value); }
        }


        public bool _isPassportNoType;
        public bool IsPassportNoType
        {
            get => _isPassportNoType;
            set { SetProperty(ref _isPassportNoType, value); }
        }

        public bool _isBirthCertificateType;
        public bool IsBirthCertificateType
        {
            get => _isBirthCertificateType;
            set { SetProperty(ref _isBirthCertificateType, value); }
        }

        private bool isNoneIdentityType;
        public bool IsNoneIdentityType
        {
            get => isNoneIdentityType;
            set { SetProperty(ref isNoneIdentityType, value); }
        }

        public bool _isDrivingLicenseType;
        public bool IsDrivingLicenseType
        {
            get => _isDrivingLicenseType;
            set { SetProperty(ref _isDrivingLicenseType, value); }
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedRelationship
        {
            get => Relationships;
            set => SetProperty(ref Relationships, value);
        }
        public Registration Registration { get; set; }

        public RegistrationMember Member { get; set; }


        public RegistrationMember MemberValidationDetails { get; set; }





        private SystemCodeDetail _selectedGender;
        public SystemCodeDetail SelectedGender
        {
            get => _selectedGender;
            set
            {
                if (this._selectedGender == value) return;
                this._selectedGender = value;
                this.OnPropertyChanged();
            }
        }

         private SystemCodeDetail _selectedRelationShip;

        public SystemCodeDetail SelectedRelationship
        {
            get => _selectedRelationShip;
            set
            {
                if (this._selectedRelationShip == value) return;
                this._selectedRelationShip = value;
                this.OnPropertyChanged();
            }

        }



        [RelayCommand]
        private async Task ConfirmMemberDetails()
        {
            try
            {
                IsBusy = true;

                var reg = this.Registration;
                var member = this.Member;
                var checkmember = this.MemberValidationDetails;

                var completedtime = DateTime.UtcNow;
                TimeSpan duration = DateTime.Parse(completedtime.ToString()).Subtract(DateTime.Parse(reg.RegistrationStartTime.ToString()));
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
            
                Message = "Validating against previously captured data .. ";

                var errorMessage = "";

                if (SelectedIdenityType != null)
                {
                    if (SelectedIdenityType.Id != member.IdentityTypeId)
                    {
                        errorMessage += "Member Identity type does not match.\n";
                    }

                    if (member.IdentityNumber != checkmember.IdentityNumber)
                    {
                        errorMessage += "Member Identity Number does not match.\n";
                    }
                }
                else
                {
                    errorMessage += "Please select the Identity Type.\n";
                }


                if (SelectedGender != null)
                {
                    if (SelectedGender.Id != member.SexId)
                    {
                        errorMessage += "Member Gender type does not match.\n";
                    }
                }
                else
                {
                    errorMessage += "Please select Member Sex.\n";
                }

                if (SelectedGender != null)
                {
                    if (SelectedGender.Id != member.SexId)
                    {
                        errorMessage += "Member Gender type does not match.\n";
                    }
                }
                else
                {
                    errorMessage += "Please select Member Sex.\n";
                }


                if (SelectedRelationship != null)
                {
                    if (SelectedRelationship.Id != member.RelationshipId)
                    {
                        errorMessage += "Member Relationship to the Household Head does not match.\n";
                    }
                }
                else
                {
                    errorMessage += "Please select member relationship to the household head.\n";
                }

                
                if (errorMessage == "")
                {

                    await Shell.Current.GoToAsync($"./{nameof(RegistrationConfirmationPage)}?{nameof(RegistrationConfirmationPage.RegistrationId)}={reg.Id}");

                }
                else
                {

                    if (errorMessage.Length > 0)
                    {

                        ValidateMessage = $"{errorMessage}";
                        await App.Current.MainPage.DisplayAlert("Mismatch Member Details", ValidateMessage, "OK");
                        IsBusy = false;

                    }
                }
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert("Success", e.Message, "OK");
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;

            }
            return;
        }

    }
}
