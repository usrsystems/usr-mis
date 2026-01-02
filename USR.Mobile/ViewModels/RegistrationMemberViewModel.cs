
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using MvvmHelpers;
using USR.Mobile.Translations;
using USR.Mobile.Rules;

namespace USR.Mobile.ViewModels
{
    public class RegistrationMemberViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _loadedDisabilities = new ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>>();

        public ObservableRangeCollection<RegistrationMember> CareGiver = new ObservableRangeCollection<RegistrationMember>();
        public ObservableRangeCollection<SystemCodeDetail> ChronicIllnessOption = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> DisabilityCareStatus = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> DisabilityType = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> EducationLevel = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> FatherAliveOption = new ObservableRangeCollection<SystemCodeDetail>();

        public DateTime fiveYearsAgo;
        public ObservableRangeCollection<SystemCodeDetail> IdentificationDocumentType = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> JobOption = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> LearningStatus = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> MaritalStatus = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> MotherAliveOption = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> Relationship = new ObservableRangeCollection<SystemCodeDetail>();

        public DateTime seventeenYearsAgo;
        public ObservableRangeCollection<SystemCodeDetail> Sex = new ObservableRangeCollection<SystemCodeDetail>();
        public DateTime seventyYearsAgo;
        public ObservableRangeCollection<RegistrationMember> Spouse = new ObservableRangeCollection<RegistrationMember>();
        public ObservableRangeCollection<SystemCodeDetail> SpouseInHousehold = new ObservableRangeCollection<SystemCodeDetail>();
        public DateTime threeYearsAgo;
        public ObservableRangeCollection<SystemCodeDetail> WorkType = new ObservableRangeCollection<SystemCodeDetail>();

        private readonly RegistrationMemberValidator _validator;

        private ICommand _saveMemberCommand;

        private RegistrationMember _selectedCg;

        private SystemCodeDetail _selectedChronicIllnessOption;

        private SystemCodeDetail _selectedDisabilityCareStatus;

        private SystemCodeDetail _selectedInSchoolStatus;

        private SystemCodeDetail _selectedDisabilityType;

        private SystemCodeDetail _selectedDisabilityTypeName;

        private SystemCodeDetail _selectedEducationLevel;
        private SystemCodeDetail _selectedFatherAliveOption;

        private SystemCodeDetail _selectedIdentificationDocumentType;

        private SystemCodeDetail _selectedJobOption;
        private SystemCodeDetail _selectedLearningStatus;

        private SystemCodeDetail _selectedMaritalStatus;

        private SystemCodeDetail _selectedMotherAliveOption;

        private SystemCodeDetail _selectedRelationship;

        private SystemCodeDetail _selectedSex;

        private RegistrationMember _selectedSpouse;

        private SystemCodeDetail _selectedSpouseInHousehold;

        private SystemCodeDetail _selectedWorkType;

        private bool isDisabled;

        private bool isDocument;

        private string documentLabel;

        private string defaultDocumentLabel = "(3.02 B)Identification Number ";

        private bool isMarried;

        private bool isNeedCare;

        private bool isInSchool;

        private bool isNotDocument;

        private bool isNotMarried;

        private bool isNotNeedCare;

        private bool isNotOver3;

        private bool isNotOver5;

        private string dateOfBirth;

        private bool isNotSpouseInHH;

        private bool isOver3;

        private bool isOver5;

        private bool isBetween17And70;

        private bool isSpouseInHH;

        private DateTime DOB;

        public RegistrationMemberViewModel(int hhId, string memberId)
        {

            if (hhId > 0)
            {
                Registration = App.Database.GetTableRow<Registration>("Registration", "Id", hhId.ToString());
            }

            if (!string.IsNullOrEmpty(memberId))
            {
                var data = App.Database.GetTableRow<RegistrationMember>("RegistrationMember", "MemberId", memberId);
                Member = data;
            }
            else
            {
                Member = new RegistrationMember
                {
                    HouseholdId = hhId,
                    MemberUniqueId = Guid.NewGuid().ToString(),
                };

                DateOfBirth = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
                DATE_OF_BIRTH = Convert.ToDateTime(DateOfBirth);
            }
            var sex = App.Database.SystemCodeDetailsGetByCode("Sex");
            var booleanOptions = App.Database.SystemCodeDetailsGetByCode("Boolean Options");
            var aliveOptions = App.Database.SystemCodeDetailsGetByCode("Household Option");
            var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "RegistrationId", hhId.ToString());

            LoadedIdentificationDocumentTypes.AddRange(App.Database.SystemCodeDetailsGetByCode("ID Document Type"));
            LoadedRelationships.AddRange(App.Database.SystemCodeDetailsGetByCode("Relationship"));
            LoadedSexs.AddRange(sex);

            LoadedMaritalStatuses.AddRange(App.Database.SystemCodeDetailsGetByCode("Marital Status"));

            LoadedSpouseInHouseholds.AddRange(aliveOptions);

            members.RemoveAll(mm => mm.MemberUniqueId == memberId);
            LoadedSpouses.AddRange(members);
            LoadedCaregivers.AddRange(members);
            LoadedFatherAliveOptions.AddRange(aliveOptions);
            LoadedMotherAliveOptions.AddRange(aliveOptions);
            LoadedChronicIllnessOptions.AddRange(aliveOptions);
            LoadedDisabilityTypes.AddRange(booleanOptions);
            LoadedDisabilityCareStatuses.AddRange(aliveOptions);
            LoadedLearningStatuses.AddRange(App.Database.SystemCodeDetailsGetByCode("Education Attendance"));
            LoadedEducationLevels.AddRange(App.Database.SystemCodeDetailsGetByCode("Education Level"));
            LoadedWorkTypes.AddRange(App.Database.SystemCodeDetailsGetByCode("Work Type"));
            LoadedJobOptions.AddRange(aliveOptions);

             SelectedRelationship = LoadedRelationships.SingleOrDefault(x => x.Id == Member.RelationshipId);
            SelectedSex = LoadedSexs.SingleOrDefault(x => x.Id == Member.SexId);
            SelectedMaritalStatus = LoadedMaritalStatuses.SingleOrDefault(x => x.Id == Member.MaritalStatusId);

            _validator = new RegistrationMemberValidator();
        }

        public Registration Registration { get; set; }

        public string DateOfBirth
        {
            get { return dateOfBirth; }
            set
            {
                if (this.dateOfBirth == value) return;
                dateOfBirth = value;
                var dob = DateTime.Parse(dateOfBirth);
                IsOver5 = dob < fiveYearsAgo;
                IsOver3 = dob < fiveYearsAgo;
                IsBetween17And70 = dob < seventeenYearsAgo && dob > seventyYearsAgo;

                this.OnPropertyChanged();
            }
        }

        public DateTime DATE_OF_BIRTH
        {
            get { return DOB; }
            set
            {
                if (this.DOB == value) return;
                DOB = value;
                var dob = DateTime.Parse(DOB.ToString());
                IsOver5 = dob < fiveYearsAgo;
                IsOver3 = dob < fiveYearsAgo;
                IsBetween17And70 = dob < seventeenYearsAgo && dob > seventyYearsAgo;

                this.OnPropertyChanged();
            }
        }

        public bool IsIprsed
        {
            get { return isIprsed; }
            set { SetProperty(ref isIprsed, value); }
        }

        private bool isIprsed;

        private bool isNotIprsed;

        public bool IsNotIprsed
        {
            get => isNotIprsed;
            set
            {
                if (SetProperty(ref isNotIprsed, value))
                    isIprsed = !isNotIprsed;
            }
        }

        public bool IsDisabled
        {
            get { return isDisabled; }
            set { SetProperty(ref isDisabled, value); }
        }

        public bool IsDocument
        {
            get { return isDocument; }
            set { SetProperty(ref isDocument, value); }
        }

        public string DocumentLabel
        {
            get { return documentLabel; }
            set { SetProperty(ref documentLabel, value); }
        }

        public bool IsMarried
        {
            get { return isMarried; }
            set { SetProperty(ref isMarried, value); }
        }

        public bool IsNeedCare
        {
            get { return isNeedCare; }
            set { SetProperty(ref isNeedCare, value); }
        }

        public bool IsInSchool
        {
            get { return isInSchool; }
            set { SetProperty(ref isInSchool, value); }
        }

        public bool IsNotDocument
        {
            get => isNotDocument;
            set
            {
                if (SetProperty(ref isNotDocument, value))
                    isDocument = !isNotDocument;
            }
        }

        public bool IsNotMarried
        {
            get => isNotMarried;
            set
            {
                if (SetProperty(ref isNotMarried, value))
                    isMarried = !isNotMarried;
            }
        }

        public bool IsNotNeedCare
        {
            get => isNotNeedCare;
            set
            {
                if (SetProperty(ref isNotNeedCare, value))
                    isNeedCare = !isNotNeedCare;
            }
        }

        public bool IsNotOver3
        {
            get => isNotOver3;
            set
            {
                if (SetProperty(ref isNotOver3, value))
                    IsOver3 = !isNotOver3;
            }
        }

        public bool IsNotOver5
        {
            get => isNotOver5;
            set
            {
                if (SetProperty(ref isNotOver5, value))
                    isOver5 = !isNotOver5;
            }
        }

        public bool IsNotSpouseInHH
        {
            get => isNotSpouseInHH;
            set
            {
                if (SetProperty(ref isNotSpouseInHH, value))
                    isSpouseInHH = !isNotSpouseInHH;
            }
        }

        public bool IsOver3
        {
            get { return isOver3; }
            set { SetProperty(ref isOver3, value); }
        }

        public bool IsBetween17And70
        {
            get { return isBetween17And70; }
            set { SetProperty(ref isBetween17And70, value); }
        }

        public bool IsOver5
        {
            get { return isOver5; }
            set { SetProperty(ref isOver5, value); }
        }

        public bool IsSpouseInHH
        {
            get { return isSpouseInHH; }
            set { SetProperty(ref isSpouseInHH, value); }
        }

        public ObservableRangeCollection<RegistrationMember> LoadedCaregivers
        {
            get => CareGiver;
            set => SetProperty(ref CareGiver, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedChronicIllnessOptions
        {
            get => ChronicIllnessOption;
            set => SetProperty(ref ChronicIllnessOption, value);
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedDisabilities
        {
            get { return _loadedDisabilities; }
            set => SetProperty(ref _loadedDisabilities, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDisabilityCareStatuses
        {
            get => DisabilityCareStatus;
            set => SetProperty(ref DisabilityCareStatus, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDisabilityTypes
        {
            get => DisabilityType;
            set => SetProperty(ref DisabilityType, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedEducationLevels
        {
            get => EducationLevel;
            set => SetProperty(ref EducationLevel, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedFatherAliveOptions
        {
            get => FatherAliveOption;
            set => SetProperty(ref FatherAliveOption, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentificationDocumentTypes
        {
            get => IdentificationDocumentType;
            set => SetProperty(ref IdentificationDocumentType, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedJobOptions
        {
            get => JobOption;
            set => SetProperty(ref JobOption, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLearningStatuses
        {
            get => LearningStatus;
            set => SetProperty(ref LearningStatus, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMaritalStatuses
        {
            get => MaritalStatus;
            set => SetProperty(ref MaritalStatus, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMotherAliveOptions
        {
            get => MotherAliveOption;
            set => SetProperty(ref MotherAliveOption, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedRelationships
        {
            get => Relationship;
            set => SetProperty(ref Relationship, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedSexs
        {
            get => Sex;
            set => SetProperty(ref Sex, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedSpouseInHouseholds
        {
            get => SpouseInHousehold;
            set => SetProperty(ref SpouseInHousehold, value);
        }

        public ObservableRangeCollection<RegistrationMember> LoadedSpouses
        {
            get => Spouse;
            set => SetProperty(ref Spouse, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWorkTypes
        {
            get => WorkType;
            set => SetProperty(ref WorkType, value);
        }

        public RegistrationMember Member { get; set; }
        public ICommand SaveMemberCommand => _saveMemberCommand ?? (_saveMemberCommand = new Command(async () => await ExecuteSaveMember()));

        public RegistrationMember SelectedCg
        {
            get => _selectedCg;
            set
            {
                if (this._selectedCg == value) return;
                this._selectedCg = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedChronicIllnessOption
        {
            get => _selectedChronicIllnessOption;
            set
            {
                if (this._selectedChronicIllnessOption == value) return;
                this._selectedChronicIllnessOption = value;

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedDisabilityCareStatus
        {
            get => _selectedDisabilityCareStatus;
            set
            {
                if (this._selectedDisabilityCareStatus == value) return;
                this._selectedDisabilityCareStatus = value;
                if (Member != null)
                {
                    var date = DateTime.Parse(DateOfBirth);
                    IsNeedCare = _selectedDisabilityCareStatus.Description == "Yes" && (date > seventyYearsAgo || date < seventeenYearsAgo);
                }

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedInSchoolStatus
        {
            get => _selectedInSchoolStatus;
            set
            {
                if (this._selectedInSchoolStatus == value) return;
                this._selectedInSchoolStatus = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedDisabilityType
        {
            get => _selectedDisabilityType;
            set
            {
                if (this._selectedDisabilityType == value) return;
                this._selectedDisabilityType = value;
                IsDisabled = _selectedDisabilityType.Description == "Yes";
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedDisabilityTypeName
        {
            get => _selectedDisabilityTypeName;
            set
            {
                if (this._selectedDisabilityTypeName == value) return;
                this._selectedDisabilityTypeName = value;

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedEducationLevel
        {
            get => _selectedEducationLevel;
            set
            {
                if (this._selectedEducationLevel == value) return;
                this._selectedEducationLevel = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedFatherAliveOption
        {
            get => _selectedFatherAliveOption;
            set
            {
                if (this._selectedFatherAliveOption == value) return;
                this._selectedFatherAliveOption = value;

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIdentificationDocumentType
        {
            get => _selectedIdentificationDocumentType;
            set
            {
                //(3.02 B)Identification Number
                if (this._selectedIdentificationDocumentType == value) return;
                this._selectedIdentificationDocumentType = value;
                IsDocument = _selectedIdentificationDocumentType.Description != "None";
                HasOtherIdentificationDocumentType = _selectedIdentificationDocumentType.Description == "Other";
                DocumentLabel = defaultDocumentLabel + " (" + _selectedIdentificationDocumentType.Description + ")";
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedJobOption
        {
            get => _selectedJobOption;
            set
            {
                if (this._selectedJobOption == value) return;
                this._selectedJobOption = value;
                HasOtherWorkType = _selectedJobOption.Description == "Other";
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedLearningStatus
        {
            get => _selectedLearningStatus;
            set
            {
                if (this._selectedLearningStatus == value) return;
                this._selectedLearningStatus = value;
                this.OnPropertyChanged();

                if (_selectedLearningStatus.Code == "03" || _selectedLearningStatus.Code == "98")
                {
                    this.IsInSchool = false;
                }
                else
                {
                    IsInSchool = true;
                }
            }
        }

        public SystemCodeDetail SelectedMaritalStatus
        {
            get => _selectedMaritalStatus;
            set
            {
                if (this._selectedMaritalStatus == value) return;
                this._selectedMaritalStatus = value;

                var possibleCodes = "Married Monogamous,Married Polygamous";
                IsMarried = possibleCodes.Contains(_selectedMaritalStatus.Description);

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedMotherAliveOption
        {
            get => _selectedMotherAliveOption;
            set
            {
                if (this._selectedMotherAliveOption == value) return;
                this._selectedMotherAliveOption = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedRelationship
        {
            get => _selectedRelationship;
            set
            {
                if (this._selectedRelationship == value) return;
                this._selectedRelationship = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedSex
        {
            get => _selectedSex;
            set
            {
                if (this._selectedSex == value) return;
                this._selectedSex = value;
                this.OnPropertyChanged();
            }
        }

        public RegistrationMember SelectedSpouse
        {
            get => _selectedSpouse;
            set
            {
                if (this._selectedSpouse == value) return;
                this._selectedSpouse = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedSpouseInHousehold
        {
            get => _selectedSpouseInHousehold;
            set
            {
                if (this._selectedSpouseInHousehold == value) return;
                this._selectedSpouseInHousehold = value;
                IsSpouseInHH = _selectedSpouseInHousehold.Description == "Yes";

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedWorkType
        {
            get => _selectedWorkType;
            set
            {
                if (this._selectedWorkType == value) return;
                this._selectedWorkType = value;
                HasOtherWorkType = this._selectedWorkType.Description == "Other";
                this.OnPropertyChanged();
            }
        }

        private bool _hasOtherWorkType;

        public bool HasOtherWorkType
        {
            get => _hasOtherWorkType;
            set
            {
                _hasOtherWorkType = value;
                this.OnPropertyChanged();
            }
        }

        private bool _hasOtherIdentificationDocumentType;

        public bool HasOtherIdentificationDocumentType
        {
            get => _hasOtherIdentificationDocumentType;
            set
            {
                _hasOtherIdentificationDocumentType = value;
                this.OnPropertyChanged();
            }
        }

        private async Task ExecuteSaveMember()
        {
            try
            {
                IsBusy = true;
                var member = this.Member;

                Message = "Validating .. ";

                var errorMessage = "";
                if (SelectedIdentificationDocumentType == null)
                    errorMessage += "Check (3.02)\n";

                if (SelectedRelationship == null)
                    errorMessage += "Check (3.03)\n";
                else
                    member.RelationshipId = SelectedRelationship.Id;

                if (SelectedSex == null)
                    errorMessage += "Check (3.04)\n";
                else
                    member.SexId = SelectedSex.Id;

                if (SelectedMaritalStatus == null)
                    errorMessage += "Check (3.06)\n";
                else
                    member.MaritalStatusId = SelectedMaritalStatus.Id;

                if (IsMarried)
                {
                    if (SelectedSpouseInHousehold == null)
                        errorMessage += "Check (3.07)\n";
                }

                if (IsSpouseInHH)
                {
                    if (SelectedSpouse == null)
                        errorMessage += "Check (3.07)\n";
                }

                if (SelectedFatherAliveOption == null)
                    errorMessage += "Check (3.08)\n";

                if (SelectedMotherAliveOption == null)
                    errorMessage += "Check (3.09)\n";

                if (SelectedChronicIllnessOption == null)
                    errorMessage += "Check (3.10)\n";

                if (SelectedDisabilityType == null)
                    errorMessage += "Check (3.11)\n";

                if (SelectedDisabilityCareStatus == null && SelectedDisabilityType?.Description == "Yes")
                {
                    errorMessage += "Check (3.12 A)\n";
                }
                var disabilities = GetDisabilities();
                if (SelectedDisabilityType.Description == "Yes" && !disabilities.Any())
                {
                    errorMessage += "Check (3.12 B)\n";
                }
                var validationResult = await _validator.ValidateAsync(member);

                if (validationResult.IsValid && errorMessage == "")
                {
                    Message = "Saving to Database Locally .. ";
                    App.Database.AddOrUpdate(member);

                    var existingDisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "RegistrationMemberId", Member.Id.ToString());

                    if (existingDisabilities.Any())
                        foreach (var item in existingDisabilities)
                            App.Database.Delete(item);

                    if (IsIprsed)
                    {
                        //Registration.CgFullName = member.FullName;
                        //Registration.CgNickName = member.NickName;
                        //App.Database.Update(Registration);
                    }
                    //check for HH head
                    if (SelectedRelationship != null && SelectedRelationship.Code == "01")
                    {
                        //Registration.HHdFullName = member.FullName;
                        //Registration.HHdNickName = member.NickName;
                        //App.Database.Update(Registration);
                    }
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ValidateMessage = GetErrorListFromValidationResult(validationResult).Replace(" id'", "");

                    if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
                    {
                        ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
                        await App.Current.MainPage.DisplayAlert(
                            title: "Please Check the Data and Try Again!!",
                            message: ValidateMessage,
                            "OK"
                        );
                        IsBusy = false;
                    }
                }
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please Correct the Data and Try Again!!",
                    message: e.Message,
                    "OK"
                );
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
            return;
        }

        private ICommand _deleteMemberCommand;

        public ICommand DeleteMemberCommand => _deleteMemberCommand ?? (_deleteMemberCommand = new Command(async () => await ExecuteDeleteMember()));

        private async Task ExecuteDeleteMember()
        {
            try
            {
                if (IsBusy) return;
                IsBusy = true;
                var confirm = await App.Current.MainPage.DisplayAlert("Please Confirm!", "The record and associated details will be deleted. This action CANNOT be reversed.", "Delete", "Cancel");

                if (confirm)
                {
                    if (IsIprsed)
                    {
                        await App.Current.MainPage.DisplayAlert(
                            title: "Operation Denied!",
                            message: "This member is the household's caregiver hence cannot be deleted at this point.",
                            "OK"
                        );
                        IsBusy = false;
                    }

                    await App.Current.MainPage.DisplayAlert(
                        title: "Operation Successful!",
                        message: "Member details have been successfully deleted.",
                        "OK"
                    );
                    IsBusy = false;
                    await Shell.Current.GoToAsync("..");
                }
                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please  Try Again!!",
                    message: e.Message,
                    "OK"
                );
                IsBusy = false;
                return;
            }
        }

        private ObservableCollection<SystemCodeDetail> GetDisabilities()
        {
            var selected = LoadedDisabilities
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        private DateTime ConvertDateOfBirth(string DoB)
        {
            return Convert.ToDateTime(DoB);
        }
    }
}