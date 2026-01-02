using Acr.UserDialogs;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Mopups.Services;
using MvvmHelpers;
using System.Collections.ObjectModel;
using System.Windows.Input;
using QA.Mobile.Controls;
using QA.Mobile.Database;
using QA.Mobile.Helpers;
using QA.Mobile.Interface;
using QA.Mobile.Models;
using QA.Mobile.Popups;
using QA.Mobile.Rules;
using QA.Mobile.Services;
using QA.Mobile.Translations;
using QA.Mobile.ViewModels.DataDownload;
using QA.Mobile.Views;


namespace QA.Mobile.ViewModels
{

    public partial class HouseholdMemberRegistrationViewModel : LocalBaseViewModel, IAsyncInitialization
    {

        public ObservableRangeCollection<MasterName> suggestedNames = new();
        public ObservableRangeCollection<Programme> Programmes = new();
        public ObservableRangeCollection<RegistrationPeriod> RegistrationPeriods = new();
        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();
        public ObservableRangeCollection<SystemCodeDetail> BooleanSchoolsAnswers = new();
        public ObservableRangeCollection<SystemCodeDetail> OwnHouseholdActivitiesAnswers = new();
        public ObservableRangeCollection<SystemCodeDetail> ParentResidence = new();
        public ObservableRangeCollection<SystemCodeDetail> ConsentReasons = new();
        public ObservableRangeCollection<SystemCodeDetail> Relationships = new();
        public ObservableRangeCollection<SystemCodeDetail> MaritalStatus = new();
        public ObservableRangeCollection<SystemCodeDetail> Gender = new();
        public ObservableRangeCollection<SystemCodeDetail> Months = new();
        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new();
        public ObservableRangeCollection<SystemCodeDetail> MotherResident = new();
        public ObservableRangeCollection<SystemCodeDetail> FatherResident = new();
        public ObservableRangeCollection<SystemCodeDetail> AttendedHighestAcademicLevel = new();
        public ObservableRangeCollection<SystemCodeDetail> MemberWorkSectors = new();
        public ObservableRangeCollection<SystemCodeDetail> MemberCanRead = new();
        public ObservableRangeCollection<SystemCodeDetail> MemberCanWrite = new();
        public ObservableRangeCollection<SystemCodeDetail> CurrentSchoolLevel = new();
        public ObservableRangeCollection<SystemCodeDetail> MemberFacialConsentNote = new();
        public ObservableRangeCollection<SystemCodeDetail> MemberFingerprintConsentNote = new();
        public ObservableRangeCollection<SystemCodeDetail> PhoneNumberOwnership = new();

        private readonly FingerPrintService _fingerPrintService;

        private ObservableRangeCollection<HouseholdMemberFingerPrint> _memberFingerPrint = [];

        private ObservableRangeCollection<HouseholdMemberMissingFingerPrint> _missingMemberFingerPrints = new();

        private ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _missingFingerReasons = new();

        public ObservableRangeCollection<SystemCodeDetail> Sector = new();

        public ObservableRangeCollection<SystemCodeDetail> EmploymentActivities = new();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> DisabilityTypes = new();
        public ObservableRangeCollection<RegistrationMember> HouseholdMembers { get; } = new();

        private SystemCodeDetail _selectedIdenityType;

        public ObservableRangeCollection<SelectableItemWrapper<RegistrationMember>> _femalehouseholdMembers = new();

        public ObservableRangeCollection<SelectableItemWrapper<RegistrationMember>> _malehouseholdMembers = new();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> AllAvaillableHands = new();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> AllAvaillableFingers = new();

        public ObservableRangeCollection<SystemCodeDetail> AgriculturalActivities = new();

        public ObservableRangeCollection<RegistrationMember> MemberMother = new();

        public ObservableRangeCollection<RegistrationMember> MemberFather = new();

        public ObservableRangeCollection<HouseholdMemberFingerPrint> AllMemberFingerPrints = new();

        public ObservableRangeCollection<SystemCodeDetail> MainApplicantConsentNoteReasons = new();

        public ObservableRangeCollection<SystemCodeDetail> MainApplicantConsentNote = new();

        private bool isEmptyMotherResident;
        private bool isEmptyFatherResident;
        private bool isMotherResident;
        private bool isFatherResident;
        private bool isAttendingSchool;
        private bool isEverAttendedSchool;
        private bool highestEducationalLevel;
        private bool hasSufferedMulnutrition;
        private bool islactatingWoman;
        private bool isFemale;
        private bool isHouseholdApplicant = false;
        private bool isHouseholdHead = false;
        private bool isICCDocumentType = false;
        private bool hasworked30Days;
        private bool notworked7Days;
        private bool needsPrenatalCare;
        private bool hasmissingFinger;
        private bool hasbothhands;
        private bool islookingforJob;
        private bool isNotOver5;
        private bool isNotOver12;
        private bool hasOtherRelationship;
        public DateTime fiveYearsAgo;
        private bool is10AndOver;
        public DateTime OneYearsAgo;
        private bool isOver5;
        private bool isOver12;
        private bool isOver16;
        public DateTime seventyYearsAgo;
        public DateTime hundredThirtyYearsAgo;
        public DateTime seventeenYearsAgo;
        public DateTime twelveYearsAgo;
        public DateTime tenYearsAgo;
        private bool isExactAge;

        private readonly ErrorLoggerService _logger;


        public HouseholdMemberRegistrationViewModel(int registrationId, string memberId = null)
        {

            if (registrationId > 0)
            {
                Registration = App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());
            }

            _fingerPrintService = new FingerPrintService();

            _logger = new ErrorLoggerService();


            FirstNameSelectedCommand = new Command(name => ExecuteFirstNameSelectedCommand(name as MasterName));
            MiddleNameSelectedCommand = new Command(name => ExecuteMiddleNameSelectedCommand(name as MasterName));
            LastNameSelectedCommand = new Command(name => ExecuteLastNameSelectedCommand(name as MasterName));
            FourthNameSelectedCommand = new Command(name => ExecuteFourthNameSelectedCommand(name as MasterName));

            //Mother Names
            MotherFirstNameSelectedCommand = new Command(name => ExecuteMotherFirstNameSelectedCommand(name as MasterName));
            MotherMiddleNameSelectedCommand = new Command(name => ExecuteMotherMiddleNameSelectedCommand(name as MasterName));
            MotherLastNameSelectedCommand = new Command(name => ExecuteMotherLastNameSelectedCommand(name as MasterName));
            MotherFourthNameSelectedCommand = new Command(name => ExecuteMotherFourthNameSelectedCommand(name as MasterName));


            //Respondent Names
            RespondentFirstNameSelectedCommand = new Command(name => ExecuteRespondentFirstNameSelectedCommand(name as MasterName));
            RespondentMiddleNameSelectedCommand = new Command(name => ExecuteRespondentMiddleNameSelectedCommand(name as MasterName));
            RespondentLastNameSelectedCommand = new Command(name => ExecuteRespondentLastNameSelectedCommand(name as MasterName));
            RespondentFourthNameSelectedCommand = new Command(name => ExecuteRespondentFourthNameSelectedCommand(name as MasterName));


            _validator = new RegistrationMemberValidator();

            CaptureICCPhotoCommand = new Command(DoCaptureICCPhoto, () => MediaPicker.IsCaptureSupported);

            CapturePassportPhotoCommand = new Command(DoCapturePassportPhoto, () => MediaPicker.IsCaptureSupported);

            OnPropertyChanged(nameof(LeftThumbFingerImagePath));
            OnPropertyChanged(nameof(LeftIndexFingerImagePath));
            OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
            OnPropertyChanged(nameof(LeftRingFingerImagePath));
            OnPropertyChanged(nameof(LeftPinkyFingerImagePath));
            OnPropertyChanged(nameof(RightThumbFingerImagePath));
            OnPropertyChanged(nameof(RightIndexFingerImagePath));
            OnPropertyChanged(nameof(RightMiddleFingerImagePath));
            OnPropertyChanged(nameof(RightRingFingerImagePath));
            OnPropertyChanged(nameof(RightPinkyFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
            OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));
            OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
            OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
            OnPropertyChanged(nameof(IsRemoveLeftPinkyEnabled));
            OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
            OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
            OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
            OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
            OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
            OnPropertyChanged(nameof(MissingMemberFingerPrints));

            UserDialogs.Instance.HideLoading();
        }

        public async Task InitializeAsync(int registrationId = 0, string memberId = null)
        {
            try
            {

                IsBusy = true;

                UserDialogs.Instance.ShowLoading("Loading...");

                if (registrationId > 0)
                {
                    var household = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationId.ToString());

                    if (!string.IsNullOrWhiteSpace(household?.PhoneNumber))
                    {
                        household.PhoneNumber = NormalizePhone(household?.PhoneNumber);
                    }

                    if (!string.IsNullOrWhiteSpace(household?.OtherPhoneNumber))
                    {
                        household.OtherPhoneNumber = NormalizePhone(household?.OtherPhoneNumber);
                        household.AlternativePhoneNumber = NormalizePhone(household?.OtherPhoneNumber);
                    }

                    Registration = household;

                    IsConsentNotGranted = Registration.SurveyConsentedId == 0;
                }

                if (!string.IsNullOrEmpty(memberId))
                {
                    var member = await App.Database.GetTableRowAsync<RegistrationMember>("RegistrationMember", "MemberUniqueId", memberId);

                    if (member != null)
                    {
                        var fingerprints = await App.Database.GetTableRowsAsync<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());
                        if (fingerprints != null)
                        {
                            AllMemberFingerPrints.AddRange(fingerprints);
                        }

                        //Member disabilities
                        var memberdisabilities = await App.Database.GetTableRowsAsync<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", member.Id.ToString());
                        var alldisabilitieslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                        var disabilitiessetups = await App.Database.SystemCodeDetailsGetByCodeAsync("DisabilityTypes");
                        if (memberdisabilities != null && memberdisabilities.Any())
                        {
                            foreach (var item in disabilitiessetups)
                            {
                                item.Description = Translate(item.Code);
                                var disability = memberdisabilities.Where(s => s.DisabilityTypeId == item.Id).FirstOrDefault();
                                if (disability != null)
                                {
                                    alldisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });

                                }
                                else
                                {
                                    alldisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });

                                }
                            }
                            LoadedTypesOfDisability.AddRange(alldisabilitieslist);
                        }
                        else
                        {
                            var allmemberdisabilitieslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                            var disabilitiessetup = await App.Database.SystemCodeDetailsGetByCodeAsync("DisabilityTypes");
                            foreach (var item in disabilitiessetup)
                            {
                                item.Description = Translate(item.Code);
                                allmemberdisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                            }

                            LoadedTypesOfDisability.AddRange(allmemberdisabilitieslist);
                        }

                        //Missing FingerPrint Reasons
                        var missingfingerprintreasons = await App.Database.GetTableRowsAsync<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", member.Id.ToString());
                        var allreasonslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                        var consentreasonsetup = await App.Database.SystemCodeDetailsGetByCodeAsync("MissingFingerReasons");
                        if (missingfingerprintreasons != null && missingfingerprintreasons.Count > 0)
                        {
                            foreach (var item in consentreasonsetup)
                            {
                                item.Description = Translate(item.Code);
                                var reason = missingfingerprintreasons.Where(s => s.ReasonId == item.Id).FirstOrDefault();
                                if (reason != null)
                                {
                                    allreasonslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });

                                }
                                else
                                {
                                    allreasonslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });

                                }
                            }

                            LoadedMissingFingerReasons.AddRange(allreasonslist);
                        }
                        else
                        {
                            var consentreasonssetup = await App.Database.SystemCodeDetailsGetByCodeAsync("MissingFingerReasons");
                            foreach (var item in consentreasonssetup)
                            {
                                item.Description = Translate(item.Code);
                                LoadedMissingFingerReasons.Add(new SelectableItemWrapper<SystemCodeDetail>
                                {
                                    Item = item,
                                    IsSelected = false
                                });
                            }
                        }


                        member.CountryCode = "+252";


                        if (!string.IsNullOrWhiteSpace(member?.PhoneNumber))
                        {
                            member.PhoneNumber = NormalizePhone(member?.PhoneNumber);
                        }

                        if (!string.IsNullOrWhiteSpace(member?.PhoneNumber))
                        {
                            member.PhoneNumber = NormalizePhone(member?.PhoneNumber);
                        }


                        member.BirthCertificateNo = member.IdentityNumber;

                        member.PassportNo = member.IdentityNumber;

                        member.DriverLicenceNo = member.IdentityNumber;

                        Member = member;


                        if (Member.DateOfBirth != null)
                        {

                            DateOfBirth = Convert.ToDateTime(Member.DateOfBirth);
                        }

                        IsEdit = true;

                        if (Member.PhoneNumber != null && Member.PhoneNumber.StartsWith("252"))
                        {
                            Member.PhoneNumber = Member.PhoneNumber.Substring(3);
                        }


                        var relationship = await App.Database.SystemCodeDetailsGetByCodeAsync("Relationship");
                        LoadedRelationship.ReplaceRange(relationship);

                        var headrelationship = await App.Database.SystemCodeDetailGetByCodeAsync("Self");
                        IsNotHouseholdHead = Member.RelationshipId != headrelationship.Id;
                    }
                    else
                    {

                        //Missing FingerPrint Reasons
                        var consentreasonssetup = await App.Database.SystemCodeDetailsGetByCodeAsync("MissingFingerReasons");
                        foreach (var item in consentreasonssetup)
                        {
                            item.Description = Translate(item.Code);
                            LoadedMissingFingerReasons.Add(new SelectableItemWrapper<SystemCodeDetail>
                            {
                                Item = item,
                                IsSelected = false
                            });
                        }



                        var allmemberdisabilitieslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                        var disabilitiessetup = await App.Database.SystemCodeDetailsGetByCodeAsync("DisabilityTypes");
                        foreach (var item in disabilitiessetup)
                        {
                            item.Description = Translate(item.Code);
                            allmemberdisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                        }

                        LoadedTypesOfDisability.AddRange(allmemberdisabilitieslist);

                        IsEdit = false;

                        //LoadRelationship
                        var relationship = await App.Database.SystemCodeDetailsGetByCodeAsync("Relationship");
                        relationship = relationship.Where(x => x.Code != "Self").ToList();
                        foreach (var item in relationship)
                        {
                            item.Description = Translate(item.Code);
                            LoadedRelationship.Add((SystemCodeDetail)item);
                        }
                    }
                }
                else
                {
                    Member = new RegistrationMember
                    {
                        HouseholdId = registrationId,
                        MemberUniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString(),
                        CountryCode = "+252"
                    };

                    if (Member != null && Member.Id > 0)
                    {
                        MemberFingerPrint = new HouseholdMemberFingerPrint
                        {
                            RespondentHouseholdId = registrationId,
                            HouseholdMemberId = Member.Id,
                        };
                    }

                    //Missing FingerPrint Reasons
                    var consentreasonssetup = await App.Database.SystemCodeDetailsGetByCodeAsync("MissingFingerReasons");
                    foreach (var item in consentreasonssetup)
                    {
                        item.Description = Translate(item.Code);
                        LoadedMissingFingerReasons.Add(new SelectableItemWrapper<SystemCodeDetail>
                        {
                            Item = item,
                            IsSelected = false
                        });
                    }



                    var allmemberdisabilitieslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                    var disabilitiessetup = await App.Database.SystemCodeDetailsGetByCodeAsync("DisabilityTypes");
                    foreach (var item in disabilitiessetup)
                    {
                        item.Description = Translate(item.Code);
                        allmemberdisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                    }

                    LoadedTypesOfDisability.AddRange(allmemberdisabilitieslist);

                    IsEdit = false;

                    //LoadRelationship
                    var relationship = await App.Database.SystemCodeDetailsGetByCodeAsync("Relationship");
                    relationship = relationship.Where(x => x.Code != "Self").ToList();
                    foreach (var item in relationship)
                    {
                        item.Description = Translate(item.Code);
                        LoadedRelationship.Add((SystemCodeDetail)item);
                    }

                }

                var today = DateTime.Now;

                var consentReasons = await App.Database.SystemCodeDetailsGetByCodeAsync("ConsentReasons");
                foreach (var item in consentReasons)
                {
                    item.Description = Translate(item.Code);
                    LoadedMainApplciantConsentReasons.Add((SystemCodeDetail)item);
                    LoadedConsentReasonsOptions.Add((SystemCodeDetail)item);
                }

                //LoadBooleanOptions
                var bololeanAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
                foreach (var item in bololeanAnswers)
                {
                    item.Description = Translate(item.Code);
                    LoadedBooleanOptions.Add((SystemCodeDetail)item);
                    LoadedMemberFacialConseNote.Add((SystemCodeDetail)item);
                    LoadedMainAplicantConseNote.Add((SystemCodeDetail)item);
                    LoadedMemberFingerprintConseNote.Add((SystemCodeDetail)item);
                }

                //LoadPhoneOwnership
                var phoneOwnership = await App.Database.SystemCodeDetailsGetByCodeAsync("PhoneOwnership");
                foreach (var item in phoneOwnership)
                {
                    item.Description = Translate(item.Code);
                    LoadedPhoneOwnership.Add((SystemCodeDetail)item);
                }

                var bololeanschoolAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("SCHOOLATTENDACE");
                foreach (var item in bololeanschoolAnswers)
                {
                    item.Description = Translate(item.Code);
                    LoadedBooleanSchoolOptions.Add((SystemCodeDetail)item);
                }


                var parentalAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("PR");
                foreach (var item in parentalAnswers)
                {
                    item.Description = Translate(item.Code.Trim());
                    LoadedParentResidenceOptions.Add((SystemCodeDetail)item);
                }

                //LoadGender
                var allmemberGender = await App.Database.SystemCodeDetailsGetByCodeAsync("Sex");
                foreach (var item in allmemberGender)
                {
                    item.Description = Translate(item.Code);
                    LoadedGender.Add((SystemCodeDetail)item);
                }

                //LoadMonths
                var allMonths = await App.Database.SystemCodeDetailsGetByCodeAsync("Months");
                foreach (var item in allMonths)
                {
                    item.Description = Translate(item.Code);
                    LoadedMonths.Add((SystemCodeDetail)item);
                }


                //LoadMaritalStatus
                var maritalStatus = App.Database.SystemCodeDetailsGetByCode("Mas");
                foreach (var item in maritalStatus)
                {
                    item.Description = Translate(item.Code);
                    LoadedMaritalStatus.Add((SystemCodeDetail)item);
                }

                //LoadAcademicLevel
                var highestlevel = await App.Database.SystemCodeDetailsGetByCodeAsync("SL");
                foreach (var item in highestlevel)
                {
                    item.Description = Translate(item.Code);
                    LoadedHighestAcademicLevel.Add((SystemCodeDetail)item);
                    LoadedCurrentSchoolLevel.Add((SystemCodeDetail)item);
                }

                //LoadMemberWorkSectors
                var memberWorkSectors = await App.Database.SystemCodeDetailsGetByCodeAsync("Sector");
                foreach (var item in memberWorkSectors)
                {
                    item.Description = Translate(item.Code);
                    LoadedMemberSectors.Add((SystemCodeDetail)item);
                }

                //LoadIdentityTypes
                var identityType = await App.Database.SystemCodeDetailsGetByCodeAsync("IDType");
                foreach (var item in identityType)
                {
                    item.Description = Translate(item.Code);
                    LoadedIdentityType.Add((SystemCodeDetail)item);
                }


                //LoadmainActivities
                var employmentactivities = await App.Database.SystemCodeDetailsGetByCodeAsync("Employment Activities");
                foreach (var item in employmentactivities)
                {
                    item.Description = Translate(item.Code);
                    LoadedEmploymentActivities.Add((SystemCodeDetail)item);
                }


                //Loaded agriculture activities
                var newagricultureActivitysetups = await App.Database.SystemCodeDetailsGetByCodeAsync("AgricultureActivities");
                foreach (var item in newagricultureActivitysetups)
                {
                    item.Description = Translate(item.Code);
                    LoadedAgriculturalActivities.Add(item);
                }


                //Main Activities
                var ownactivities = await App.Database.SystemCodeDetailsGetByCodeAsync("MAINACTIVITYINTENTION");
                foreach (var item in ownactivities)
                {
                    item.Description = Translate(item.Code);
                    LoadedMemberWorkedOwnActivities.Add((SystemCodeDetail)item);
                }


                var suggestednames = await App.Database.GetTableRowsAsync<MasterName>("MasterName");
                foreach (var item in suggestednames)
                {
                    LoadedSuggestedNames.Add((MasterName)item);
                }


                if (Member != null)
                {

                    SelectedIdenityType = LoadedIdentityType.FirstOrDefault(x => x.Id == Member.IdentityTypeId) ?? null;

                    SelectedGender = LoadedGender.FirstOrDefault(x => x.Id == Member.SexId) ?? null;

                    SelectedIsMotherResident = LoadedParentResidenceOptions.FirstOrDefault(x => x.Id == Member.IsMotherResidentId) ?? null;

                    SelectedIsFatherResident = LoadedParentResidenceOptions.FirstOrDefault(x => x.Id == Member.IsFatherResidentId) ?? null;

                    SelectedPregnantLactating = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.IsPregnantId) ?? null;

                    SelectedMaritalStatus = LoadedMaritalStatus.FirstOrDefault(x => x.Id == Member.MaritalStatusId) ?? null;

                    SelectedMemberWrite = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.MemberCanWriteId) ?? null;

                    SelectedMemberCanRead = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.MemberCanReadId) ?? null;

                    SelectedIsAttendingSchool = LoadedBooleanSchoolOptions.FirstOrDefault(x => x.Id == Member.IsAttendingSchoolId) ?? null;

                    SelectedCurrentSchoolLevel = LoadedCurrentSchoolLevel.FirstOrDefault(x => x.Id == Member.CurrentSchoolLevelId) ?? null;

                    SelectedAttendedSchool = LoadedBooleanSchoolOptions.FirstOrDefault(x => x.Id == Member.HasAttendedSchoolId) ?? null;

                    SelectedHighestAttendedSchoolLevel = LoadedHighestAcademicLevel.FirstOrDefault(x => x.Id == Member.HighestSchoolLevelId) ?? null;

                    SelectedReceivedTreatment = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasReceivedTreatmentId) ?? null;

                    SelectedhasReceivedVaccine = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasReceivedVaccineId) ?? null;

                    SelectedReceivedPrenatalCare = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasReceivedPreNatalCareId) ?? null;

                    SelectedHasChronicillness = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasChronicIllnessId) ?? null;

                    SelectedHasHealthInsurance = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasHealthInsuranceId) ?? null;

                    SelectedWorkedInMonth = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasWorkedInMonthId) ?? null;

                    SelectedHasJobAbsentReturnTo = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasJobAbsentReturnToId) ?? null;

                    SelectedMonthActivity = LoadedEmploymentActivities.FirstOrDefault(x => x.Id == Member.MonthMainActivityId) ?? null;

                    SelectedSector = LoadedMemberSectors.FirstOrDefault(x => x.Id == Member.SectorId) ?? null;

                    SelectedJobSearching = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.IsJobSearchingId) ?? null;

                    SelectedAvaillableImmediately = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.AvaillableToWorkImmidiatelyId) ?? null;

                    SelectedYearActivity = LoadedEmploymentActivities.FirstOrDefault(x => x.Id == Member.YearMainActivityId) ?? null;

                    SelectedIsExactBirthDate = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.KnowsDOBId) ?? null;

                    SelectedMother = LoadedMemberMothers.FirstOrDefault(x => x.Id == Member.MotherId) ?? null;

                    SelectedMemberFather = LoadedMemberFathers.FirstOrDefault(x => x.Id == Member.FatherId) ?? null;

                    SelectedMemberMother = LoadedMemberMothers.FirstOrDefault(x => x.Id == Member.MotherId) ?? null;

                    SelectedOwnActivities = LoadedMemberWorkedOwnActivities.FirstOrDefault(x => x.Id == Member.WorkedInOwnHouseholdFarmingId) ?? null;

                    SelectedMemberFacialConsentNote = LoadedMainAplicantConseNote.FirstOrDefault(x => x.Id == Member.MemberFacialConsentId) ?? null;

                    SelectedMemberFingerprintConsentNote = LoadedMainAplicantConseNote.FirstOrDefault(x => x.Id == Member.MemberFingerprintConsentId) ?? null;

                    SelectedMemberConsentReasons = LoadedMainApplciantConsentReasons.FirstOrDefault(x => x.Id == Member.MemberConsentReasonId) ?? null;

                    SelectedApplicantNominatedHHHead = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.NominatedAsAlternateHHHeadId) ?? null;

                    SelectedAttendingSchool = LoadedBooleanSchoolOptions.FirstOrDefault(x => x.Id == Member.HasAttendedSchoolId) ?? null;

                    SelectedAgriculturalActivity = LoadedAgriculturalActivities.FirstOrDefault(x => x.Id == Member.AgriculturalActivityTypeId) ?? null;

                    SelectedPregnantLactating = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.IsPregnantId) ?? null;

                    SelectedRelationship = LoadedRelationship.FirstOrDefault(x => x.Id == Member.RelationshipId) ?? null;

                    SelectedMonth = LoadedMonths.FirstOrDefault(x => x.Id == Member.MonthOfBirthId) ?? null;

                    SelectedHouseholdMemberIsRespondent = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.IsRespondentId) ?? null;

                    SelectedMasterFirstNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.FirstName);

                    SelectedMasterMiddleNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.MiddleName);

                    SelectedMasterLastNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.LastName);

                    SelectedMasterFourthNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.OtherNames);

                    SelectedMotherFirstNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.MotherFirstName);

                    SelectedMotherMiddleNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.MotherMiddleName);

                    SelectedMotherLastNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.MotherLastName);

                    SelectedMotherFourthNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Member.MotherOtherNames);

                    if (SelectedRelationship != null && SelectedRelationship.Code == "Guardian")
                    {
                        SelectedIdenityType = LoadedIdentityType.FirstOrDefault(x => x.Id == Registration.IdentityTypeId) ?? null;

                        SelectedPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.PhoneOwnershipId) ?? null;

                        SelectedAlternativePhoneOption = BooleanAnswers.FirstOrDefault(x => x.Id == Registration.HasAlternatePhoneId) ?? null;

                        SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.AlternatePhoneOwnershipId) ?? null;

                        SelectedMemberFacialConsentNote = LoadedMemberFacialConseNote.FirstOrDefault(x => x.Id == Registration.RespondentFingerPrintConsentId) ?? null;

                        SelectedMemberFingerprintConsentNote = LoadedMemberFingerprintConseNote.FirstOrDefault(x => x.Id == Registration.RespondentFacialConsentId) ?? null;

                    }


                    // Household members
                    var boolyesoption = await App.Database.SystemCodeDetailGetByCodeAsync("BA", "Yes");
                    var householdmembers = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", Registration.Id.ToString());
                    if (householdmembers.Any())
                    {
                        var alternateHouseholdHead = householdmembers.Where(c => c.NominatedAsAlternateHHHeadId != null && c.NominatedAsAlternateHHHeadId == boolyesoption.Id).ToList();
                        if (alternateHouseholdHead.Any())
                        {
                            CanBeAlternateHouseholdHead = false;
                        }
                        else
                        {
                            CanBeAlternateHouseholdHead = SelectedRelationship != null && SelectedRelationship.Code != "Self" ? true : false;
                        }
                    }
                    else
                    {
                        CanBeAlternateHouseholdHead = SelectedRelationship != null && SelectedRelationship.Code != "Self" ? true : false;
                    }

                    var respondent = householdmembers.Where(x => x.IsRespondentId != null && x.IsRespondentId == boolyesoption.Id).ToList();
                    if (respondent != null && respondent.Any())
                    {
                        IsHouseholdRespodentNotProvided = false;
                    }
                    else
                    {
                        IsHouseholdRespodentNotProvided = true;
                    }


                    //Loaded FINGERS
                    var missingfingerslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                    var missingfingerslistsetups = await App.Database.SystemCodeDetailsGetByCodeAsync("FingersTypes");
                    foreach (var item in missingfingerslistsetups)
                    {
                        missingfingerslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                    }


                    LoadedAllFingers.AddRange(missingfingerslist);


                    var handstypeslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                    var handstypeslistsetups = await App.Database.SystemCodeDetailsGetByCodeAsync("HandTypes");
                    foreach (var item in handstypeslistsetups)
                    {
                        handstypeslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                    }

                    LoadedAllHands.AddRange(handstypeslist);

                    await LoadHouseholdHeadFingerPrintsAsync(Member.Id);

                    IdentificationImagePath = Member.IdentificationPhoto;

                    PassportPhotoImagePath = Member.PassportPhoto;

                    Member.CountryCode = "+252";

                    UserDialogs.Instance.HideLoading();
                }
                else
                {

                    SelectedRelationship = LoadedRelationship.FirstOrDefault(x => x.Id == Registration.ApplicantRelationshipId) ?? null;

                    SelectedIdenityType = LoadedIdentityType.FirstOrDefault(x => x.Id == Registration.IdentityTypeId) ?? null;

                    SelectedPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.PhoneOwnershipId) ?? null;

                    SelectedAlternativePhoneOption = BooleanAnswers.FirstOrDefault(x => x.Id == Registration.HasAlternatePhoneId) ?? null;

                    SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.AlternatePhoneOwnershipId) ?? null;

                    SelectedMemberFacialConsentNote = LoadedMemberFacialConseNote.FirstOrDefault(x => x.Id == Registration.RespondentFingerPrintConsentId) ?? null;

                    SelectedMemberFingerprintConsentNote = LoadedMemberFingerprintConseNote.FirstOrDefault(x => x.Id == Registration.RespondentFacialConsentId) ?? null;

                    SelectedMemberConsentReasons = LoadedMainApplciantConsentReasons.FirstOrDefault(x => x.Id == Registration.RespondentConsentReasonId) ?? null;

                    SelectedRespondentFirstNameShowPopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.FirstName);

                    SelectedRespondentMiddleNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.MiddleName);

                    SelectedRespondentLastNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.LastName);

                    SelectedRespondentFourthNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.OtherNames);


                    IsOver12 = true;
                }
            }
            catch (Exception ex)
            {
                await UserDialogs.Instance.AlertAsync("Failed to load household member data." + ex.Message.ToString());
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                IsBusy = false;
            }
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedMissingFingerReasons
        {
            get => _missingFingerReasons;
            set
            {
                if (SetProperty(ref _missingFingerReasons, value))
                {
                    OnPropertyChanged(nameof(LoadedMissingFingerReasons));
                }
            }
        }

        private string? NormalizePhone(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("252"))
                digits = digits.Substring(3);

            return digits;
        }

        private string? ToFullPhone(string? normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            var digits = new string(normalized.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("252"))
                return digits;

            return $"252{digits}";
        }


        private async Task LoadHouseholdHeadFingerPrintsAsync(int id)
        {
            var items = await App.Database.GetTableRowsAsync<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", id.ToString());
            MemberFingerPrints.Clear();
            MemberFingerPrints.AddRange(items);
            if (MemberFingerPrints != null && MemberFingerPrints.Any())
            {
                if (MemberFingerPrints.Count < 10)
                {
                    HasMissingBiometrics = true;
                }
                else
                {
                    HasMissingBiometrics = false;
                }
                LeftThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_THUMB"));
                LeftIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_INDEX"));
                LeftMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_MIDDLE"));
                LeftRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_RING"));
                LeftPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_PINKY"));
                RightThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_THUMB"));
                RightIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_INDEX"));
                RightMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_MIDDLE"));
                RightRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_RING"));
                RightPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_PINKY"));
                IsRemoveLeftThumbEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_THUMB");
                IsRemoveLeftIndexEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_INDEX");
                IsRemoveLeftMiddleEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_MIDDLE");
                IsRemoveLeftRingEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_RING");
                IsRemoveLeftPinkyEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_PINKY");
                IsRemoveRightThumbEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_THUMB");
                IsRemoveRightIndexEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_INDEX");
                IsRemoveRightMiddleEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_MIDDLE");
                IsRemoveRightRingEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_RING");
                IsRemoveRightPinkyEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_PINKY");

            }
            else
            {
                HasMissingBiometrics = true;
            }
        }

        // Finger image paths (can be null or a file path)
        [ObservableProperty] private ImageSource leftThumbFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource leftIndexFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource leftMiddleFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource leftRingFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource leftPinkyFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource rightThumbFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource rightIndexFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource rightMiddleFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource rightRingFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");
        [ObservableProperty] private ImageSource rightPinkyFingerImagePath = Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");

        // Enable/disable capture buttons
        [ObservableProperty] private bool isRemoveLeftThumbEnabled = false;
        [ObservableProperty] private bool isRemoveLeftIndexEnabled = false;
        [ObservableProperty] private bool isRemoveLeftMiddleEnabled = false;
        [ObservableProperty] private bool isRemoveLeftRingEnabled = false;
        [ObservableProperty] private bool isRemoveLeftPinkyEnabled = false;
        [ObservableProperty] private bool isRemoveRightThumbEnabled = false;
        [ObservableProperty] private bool isRemoveRightIndexEnabled = false;
        [ObservableProperty] private bool isRemoveRightMiddleEnabled = false;
        [ObservableProperty] private bool isRemoveRightRingEnabled = false;
        [ObservableProperty] private bool isRemoveRightPinkyEnabled = false;


        [RelayCommand]
        public async Task CaptureLeftThumb()
        {
            var fingerResult = await CaptureFinger("LEFT_THUMB", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {

                IsRemoveLeftThumbEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    return LeftThumbFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(LeftThumbFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
        }

        [RelayCommand]
        public async Task CaptureLeftIndex()
        {
            var fingerResult = await CaptureFinger("LEFT_INDEX", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {

                IsRemoveLeftIndexEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    LeftIndexFingerImagePath = UpdateImageSource(fingerResult.ImagePath);
                });
            }
            OnPropertyChanged(nameof(LeftIndexFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));

        }
        [RelayCommand]
        public async Task CaptureLeftMiddle()
        {
            var fingerResult = await CaptureFinger("LEFT_MIDDLE", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {

                IsRemoveLeftMiddleEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    LeftMiddleFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
        }
        [RelayCommand]
        public async Task CaptureLeftRing()
        {
            var fingerResult = await CaptureFinger("LEFT_RING", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {

                IsRemoveLeftRingEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    LeftRingFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(LeftRingFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
        }

        [RelayCommand]
        public async Task CaptureLeftPinky()
        {
            var fingerResult = await CaptureFinger("LEFT_PINKY", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {
                IsRemoveLeftPinkyEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    LeftPinkyFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(LeftPinkyFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveLeftPinkyEnabled));
        }




        [RelayCommand]
        public async Task CaptureRightThumb()
        {
            RightThumbFingerImagePath = "";
            var fingerResult = await CaptureFinger("RIGHT_THUMB", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {
                IsRemoveRightThumbEnabled = true;

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    RightThumbFingerImagePath = UpdateImageSource(fingerResult.ImagePath);
                });
            }
            OnPropertyChanged(nameof(RightThumbFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
        }
        [RelayCommand]
        public async Task CaptureRightIndex()
        {
            var fingerResult = await CaptureFinger("RIGHT_INDEX", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {
                IsRemoveRightIndexEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    RightIndexFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(RightIndexFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
        }
        [RelayCommand]
        public async Task CaptureRightMiddle()
        {
            var fingerResult = await CaptureFinger("RIGHT_MIDDLE", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {

                IsRemoveRightMiddleEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    RightMiddleFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(RightMiddleFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
        }
        [RelayCommand]
        public async Task CaptureRightRing()
        {
            var fingerResult = await CaptureFinger("RIGHT_RING", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {
                IsRemoveRightRingEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    RightRingFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(RightRingFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
        }
        [RelayCommand]
        public async Task CaptureRightPinky()
        {
            RightPinkyFingerImagePath = "";
            var fingerResult = await CaptureFinger("RIGHT_PINKY", Registration.UniqueId);
            if (fingerResult?.ImagePath is not null)
            {

                IsRemoveRightPinkyEnabled = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    RightPinkyFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

                });
            }
            OnPropertyChanged(nameof(RightPinkyFingerImagePath));
            OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
        }

        public void UpdateFingers(FingerPrintCaptureResult model, string bmp, string wsq, string isoPath)
        {
            var fingertype = App.Database.SystemCodeDetailGetByCode("FingersTypes", model.FingerType.ToString());
            if (MemberFingerPrints.Any(x => x.FingerTypeCode == model.FingerType))
            {
                MemberFingerPrints.Remove(MemberFingerPrints.Single(x => x.FingerTypeCode == model.FingerType));
            }

            var newOne = new HouseholdMemberFingerPrint()
            {
                Bmp = bmp,
                RespondentHouseholdId = Registration.Id,
                FingerTypeCode = model.FingerType,
                FingerTypeId = fingertype?.Id ?? 0,
                Wsq = wsq,
                Iso = isoPath,
            };
            MemberFingerPrints.Add(newOne);

            if (MemberFingerPrints != null && MemberFingerPrints.Any() && MemberFingerPrints.Count < 10)
            {
                HasMissingBiometrics = true;
            }
            else
            {
                HasMissingBiometrics = false;
            }

            OnPropertyChanged(nameof(MemberFingerPrints));
        }


        public static string GetFingerName(string fingerCode)
        {
            if (string.IsNullOrWhiteSpace(fingerCode))
                return string.Empty;
            var parts = fingerCode.Split('_');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0)
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i][1..].ToLower();
            }
            return string.Join(" ", parts);
        }
        public bool IsImageCaptured(ObservableRangeCollection<HouseholdMemberFingerPrint> files, string name)
        {
            return files?.Any(x => x.Bmp?.Contains(name) == true) == true;
        }
        public string? GetImageCaptured(ObservableRangeCollection<HouseholdMemberFingerPrint> files, string name)
        {
            if (files == null || !files.Any())
                return "";

            var path = files.FirstOrDefault(x => x.Bmp != null && x.Bmp.Contains(name))?.Bmp;
            return path;
        }
        private async Task<MyFingerPrintResult?> CaptureFinger(string finger, string memberId)
        {
            var model = new MyFingerPrintResult();
            UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
            IsBusy = true;
            try
            {
                var initResult = await _fingerPrintService.LaunchAsync();
                if (initResult.Success)
                {
                    UserDialogs.Instance.HideLoading();
                    UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                    var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{finger}", Registration.Id, 3, 3, false));
                    UserDialogs.Instance.HideLoading();

                    if (captureResult != null && captureResult.Success == true)
                    {
                        UserDialogs.Instance.ShowLoading($"Processing Captured {GetFingerName(finger)} Fingerprint, Please Wait.........", MaskType.Gradient);

                        if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                        {
                            await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                            UserDialogs.Instance.HideLoading();
                            await _fingerPrintService.ReleaseAsync();
                            IsBusy = false;
                            return null;
                        }

                        if (captureResult.Area < 60 || captureResult.Area is null)
                        {
                            await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The {GetFingerName(finger)} Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                            UserDialogs.Instance.HideLoading();
                            IsBusy = false;
                            return null;
                        }

                        if (captureResult.Quality < 60 || captureResult.Quality is null)
                        {
                            await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                            UserDialogs.Instance.HideLoading();
                            await _fingerPrintService.ReleaseAsync();
                            IsBusy = false;
                            return null;
                        }

                        // check if Finger exists in any members saved Finger on Memory
                        if (MemberFingerPrints.Any())
                        {
                            foreach (var memberFp in MemberFingerPrints)
                            {
                                if (memberFp.FingerTypeCode == captureResult.FingerType && memberFp.HouseholdMemberId is not null)
                                {
                                    continue;
                                }


                                if (!string.IsNullOrEmpty(memberFp.Iso) && File.Exists(memberFp.Iso))
                                {
                                    var memberWsq = await File.ReadAllBytesAsync(memberFp.Iso);
                                    var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(memberWsq, captureResult.Iso2011Template));
                                    if (score > 60)
                                    {
                                        await UserDialogs.Instance.AlertAsync(title: "Matching", message: $"This finger print has already been captured as {GetFingerName(memberFp.FingerTypeCode)}. Capture correct Finger ", okText: "OK"); UserDialogs.Instance.HideLoading();
                                        await _fingerPrintService.ReleaseAsync();
                                        return null;
                                    }
                                    else if (score < 0)
                                    {
                                        await UserDialogs.Instance.AlertAsync(title: "Error", message: $"{score} -  ", okText: "OK");
                                        UserDialogs.Instance.HideLoading();
                                        await _fingerPrintService.ReleaseAsync();
                                        return null;
                                    }
                                }
                            }
                        }

                        //Check if Finger exists on Any saved FMRs on FIle System
                        // Read all Saved FPs
                        var allFingerPrints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint").ToList();
                        if (allFingerPrints.Any())
                        {
                            foreach (var fp in allFingerPrints)
                            {
                                if (fp.FingerTypeCode == captureResult.FingerType && fp.HouseholdMemberId is not null)
                                {
                                    continue;
                                }

                                if (!string.IsNullOrEmpty(fp.Iso) && File.Exists(fp.Iso))
                                {
                                    var fmrData = await File.ReadAllBytesAsync(fp.Iso!);

                                    var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(fmrData, captureResult.Iso2011Template));

                                    if (score > 60 && Registration != null)
                                    {
                                        await UserDialogs.Instance.AlertAsync(title: "Matching Finger", message: $"This finger print has already been captured as {GetFingerName(fp.FingerTypeCode!)}. Capture correct Finger ", okText: "OK");
                                        UserDialogs.Instance.HideLoading();
                                        await _fingerPrintService.ReleaseAsync();
                                        return null;
                                    }
                                    else if (score < 0)
                                    {
                                        await UserDialogs.Instance.AlertAsync(title: "Error", message: $"{score} -  ", okText: "OK");
                                        UserDialogs.Instance.HideLoading();
                                        await _fingerPrintService.ReleaseAsync();
                                        return null;
                                    }
                                }
                            }
                        }

                        var fpBmp = _fingerPrintService.GenerateBmp(captureResult.FpImage);
                        var imagePathTask = _fingerPrintService.SaveImageAsync(fpBmp, $"{Registration.Id}_{finger}", "bmp");
                        var wsqPathTask = _fingerPrintService.SaveImageAsync(captureResult.WsqTemplate, $"{Registration.Id}_{finger}", "wsq");
                        var isoPathTask = _fingerPrintService.SaveImageAsync(captureResult.Iso2011Template, $"{Registration.Id}_{finger}", "fmr");

                        await Task.WhenAll(imagePathTask, wsqPathTask, isoPathTask);

                        var imagePath = imagePathTask.Result;
                        var wsqPath = wsqPathTask.Result;
                        var isoPath = isoPathTask.Result;

                        model.ImagePath = imagePath;
                        model.WsqPath = wsqPath;
                        model.IsoPath = isoPath;

                        UpdateFingers(captureResult, model.ImagePath, model.WsqPath, model.IsoPath);
                    }
                    else
                    {
                        UserDialogs.Instance.HideLoading();
                        await UserDialogs.Instance.AlertAsync(title: "Missing Finger", message: $"There was an issue  getting the {GetFingerName(finger)} finger, Please try again. {captureResult.Message}", okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        await _fingerPrintService.ReleaseAsync();
                        return null;
                    }
                }
                else
                {
                    await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;
                    await _fingerPrintService.ReleaseAsync();
                    return null;
                }
            }
            catch (Exception ex)
            {
                await UserDialogs.Instance.AlertAsync(title: "Fatal Error", message: ex.Message, okText: "OK");
                await _fingerPrintService.ReleaseAsync();
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                IsBusy = false;
                try
                {
                    _ = _fingerPrintService.ReleaseAsync();
                }
                catch (Exception e)
                {
                    await UserDialogs.Instance.AlertAsync(title: "Fatal Error", message: e.Message, okText: "OK");
                }
            }
            return model;

        }



        public ImageSource UpdateImageSource(string? fingerResult)
        {
            if (string.IsNullOrEmpty(fingerResult))
                return Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");

            return new UriImageSource
            {
                Uri = new Uri($"file://{fingerResult}?t={DateTime.Now.Ticks}"),
                CachingEnabled = false,
            };
        }
        public ImageSource UpdateImageSourceNoTicks(string? fingerResult)
        {
            if (string.IsNullOrEmpty(fingerResult))
                return Microsoft.Maui.Controls.ImageSource.FromFile("fingerplaceholder.png");

            // If the path is a remote URL, use UriImageSource
            if (Uri.TryCreate(fingerResult, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return new UriImageSource
                {
                    Uri = uri,
                    CachingEnabled = false,
                };
            }
            // Otherwise, treat as a local file
            return Microsoft.Maui.Controls.ImageSource.FromFile(fingerResult);
        }


        [RelayCommand]
        public async Task RemoveLeftThumbFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveLeftIndexFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveLeftMiddleFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveLeftRingFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveLeftPinkyFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveRightThumbFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveRightIndexFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveRightMiddleFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveRightRingFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        [RelayCommand]
        public async Task RemoveRightPinkyFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
        public async Task RemoveFingerPrintAsync(string finger)
        {
            finger = finger.ToUpper();
            IsBusy = true;
            try
            {
                await _fingerPrintService.RemoveImageAsync($"{Registration.Id}_{finger}.bmp");
                await _fingerPrintService.RemoveImageAsync($"{Registration.Id}_{finger}.wsq");
                await _fingerPrintService.RemoveImageAsync($"{Registration.Id}_{finger}.fmr");

                var theFingerToRemove = MemberFingerPrints.FirstOrDefault(x => x.HouseholdMemberId is null && x.RespondentHouseholdId == Registration.Id && x.FingerTypeCode?.Contains(finger) == true);

                if (theFingerToRemove != null)
                {
                    MemberFingerPrints.Remove(theFingerToRemove);
                    OnPropertyChanged(nameof(MemberFingerPrints));
                }
                if (finger.Contains("RIGHT_THUMB"))
                {
                    IsRemoveRightThumbEnabled = false;
                    RightThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_THUMB"));
                    OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
                    OnPropertyChanged(nameof(RightThumbFingerImagePath));

                }
                if (finger.Contains("RIGHT_INDEX"))
                {
                    RightIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_INDEX"));
                    IsRemoveRightIndexEnabled = false;
                    OnPropertyChanged(nameof(RightIndexFingerImagePath));
                    OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
                }
                if (finger.Contains("RIGHT_MIDDLE"))
                {
                    RightMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_MIDDLE"));
                    IsRemoveRightMiddleEnabled = false;
                    OnPropertyChanged(nameof(RightMiddleFingerImagePath));
                    OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
                }

                if (finger.Contains("RIGHT_RING"))
                {
                    RightRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_RING"));
                    IsRemoveRightRingEnabled = false;
                    OnPropertyChanged(nameof(RightRingFingerImagePath));
                    OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
                }
                if (finger.Contains("RIGHT_PINKY"))
                {
                    RightPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_PINKY"));
                    IsRemoveRightPinkyEnabled = false;
                    OnPropertyChanged(nameof(RightPinkyFingerImagePath));
                    OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
                }
                if (finger.Contains("LEFT_THUMB"))
                {
                    IsRemoveLeftThumbEnabled = false;
                    LeftThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_THUMB"));
                    OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
                    OnPropertyChanged(nameof(LeftThumbFingerImagePath));
                }
                if (finger.Contains("LEFT_INDEX"))
                {
                    LeftIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_INDEX"));
                    IsRemoveLeftIndexEnabled = false;
                    OnPropertyChanged(nameof(LeftIndexFingerImagePath));
                    OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));
                }
                if (finger.Contains("LEFT_MIDDLE"))
                {
                    LeftMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_MIDDLE"));
                    IsRemoveLeftMiddleEnabled = false;
                    OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
                    OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
                }

                if (finger.Contains("LEFT_RING"))
                {
                    LeftRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_RING"));
                    IsRemoveLeftRingEnabled = false;
                    OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
                    OnPropertyChanged(nameof(LeftRingFingerImagePath));
                }
                if (finger.Contains("LEFT_PINKY"))
                {
                    LeftPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_PINKY"));
                    IsRemoveLeftPinkyEnabled = false;
                    OnPropertyChanged(nameof(IsRemoveLeftPinkyEnabled));
                    OnPropertyChanged(nameof(LeftPinkyFingerImagePath));
                }

            }
            catch (Exception ex)
            {
                await UserDialogs.Instance.AlertAsync("Error removing fingerprint", "Error", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public ObservableRangeCollection<HouseholdMemberMissingFingerPrint> MissingMemberFingerPrints
        {
            get { return _missingMemberFingerPrints; }
            set { SetProperty(ref _missingMemberFingerPrints, value); }
        }

        public ObservableRangeCollection<HouseholdMemberFingerPrint> MemberFingerPrints
        {
            get { return _memberFingerPrint; }
            set { SetProperty(ref _memberFingerPrint, value); }
        }
        public ObservableRangeCollection<MasterName> LoadedSuggestedNames
        {
            get => suggestedNames;
            set => SetProperty(ref suggestedNames, value);
        }

        //Morther First Name
        public ICommand MotherFirstNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MotherFirstNameShowPopup()
        {
            try
            {
                var popup = new ChooseMotherFirstName(SelectedMotherFirstNamePopup)
                {
                    MotherFirstNameSelectedCommand = MotherFirstNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMotherFirstNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteMotherFirstNameSelectedCommand(MasterName firstname)
        {
            SelectedMotherFirstNamePopup = firstname;
        }

        //Mother First Name
        private MasterName _selectedMotherFirstNamePopup;
        public MasterName SelectedMotherFirstNamePopup
        {
            get => _selectedMotherFirstNamePopup;
            set
            {
                if (this._selectedMotherFirstNamePopup == value) return;
                this._selectedMotherFirstNamePopup = value;
                if (_selectedMotherFirstNamePopup != null && _selectedMotherFirstNamePopup.Name != "None")
                {
                    Member.MotherFirstName = _selectedMotherFirstNamePopup.Name;
                }

                this.OnPropertyChanged();
            }
        }


        //Mother Middle Name
        public ICommand MotherMiddleNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MotherMiddleNameShowPopup()
        {
            try
            {
                var popup = new ChooseMotherMiddleNamePopup(SelectedMotherMiddleNamePopup)
                {
                    MotherMiddleNameSelectedCommand = MotherMiddleNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMotherMiddleNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteMotherMiddleNameSelectedCommand(MasterName firstname)
        {
            SelectedMotherMiddleNamePopup = firstname;
        }

        //Mother Middle Name
        private MasterName _selectedMotherMiddleNamePopup;
        public MasterName SelectedMotherMiddleNamePopup
        {
            get => _selectedMotherMiddleNamePopup;
            set
            {
                if (this._selectedMotherMiddleNamePopup == value) return;
                this._selectedMotherMiddleNamePopup = value;
                if (_selectedMotherMiddleNamePopup != null && _selectedMotherMiddleNamePopup.Name != "None")
                {
                    Member.MotherMiddleName = _selectedMotherMiddleNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }

        //Mother Last Name
        private MasterName _selectedMotherLastNamePopup;
        public MasterName SelectedMotherLastNamePopup
        {
            get => _selectedMotherLastNamePopup;
            set
            {
                if (this._selectedMotherLastNamePopup == value) return;
                this._selectedMotherLastNamePopup = value;
                if (_selectedMotherLastNamePopup != null && _selectedMotherLastNamePopup.Name != "None")
                {
                    Member.MotherLastName = _selectedMotherLastNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }


        public ICommand MotherLastNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MotherLastNameShowPopup()
        {
            try
            {
                var popup = new ChooseMotherLastNamePopup(SelectedMotherLastNamePopup)
                {
                    MotherLastNameSelectedCommand = MotherLastNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMotherLastNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteMotherLastNameSelectedCommand(MasterName firstname)
        {
            SelectedMotherLastNamePopup = firstname;
        }


        //Mother Fourth Name
        private MasterName _selectedMotherFourthNamePopup;
        public MasterName SelectedMotherFourthNamePopup
        {
            get => _selectedMotherFourthNamePopup;
            set
            {
                if (this._selectedMotherFourthNamePopup == value) return;
                this._selectedMotherFourthNamePopup = value;
                if (_selectedMotherFourthNamePopup != null && _selectedMotherFourthNamePopup.Name != "None")
                {
                    Member.MotherOtherNames = _selectedMotherFourthNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }



        public ICommand MotherFourthNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MotherFourthNameShowPopup()
        {
            try
            {
                var popup = new ChooseMotherFourthNamePopup(SelectedMotherFourthNamePopup)
                {
                    MotherFourthNameSelectedCommand = MotherFourthNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMotherFourthNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteMotherFourthNameSelectedCommand(MasterName firstname)
        {
            SelectedMotherFourthNamePopup = firstname;
        }


        //Respondent Names
        //Respondent First Name
        public ICommand RespondentFirstNameSelectedCommand { get; }

        [RelayCommand]
        private async Task RespondentFirstNameShowPopup()
        {
            try
            {
                var popup = new ChooseRespondentFirstNamePopup(SelectedRespondentFirstNameShowPopup)
                {
                    RespondentFirstNameSelectedCommand = RespondentFirstNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedRespondentFirstNameShowPopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteRespondentFirstNameSelectedCommand(MasterName firstname)
        {
            SelectedRespondentFirstNameShowPopup = firstname;
        }

        //Mother First Name
        private MasterName _selectedRespondentFirstNameShowPopup;
        public MasterName SelectedRespondentFirstNameShowPopup
        {
            get => _selectedRespondentFirstNameShowPopup;
            set
            {
                if (this._selectedRespondentFirstNameShowPopup == value) return;
                this._selectedRespondentFirstNameShowPopup = value;
                if (_selectedRespondentFirstNameShowPopup != null && _selectedRespondentFirstNameShowPopup.Name != "None")
                {
                    Registration.FirstName = _selectedRespondentFirstNameShowPopup.Name;
                }

                this.OnPropertyChanged();
            }
        }


        //Respondent Middle Name
        public ICommand RespondentMiddleNameSelectedCommand { get; }

        [RelayCommand]
        private async Task RespondentMiddleNameShowPopup()
        {
            try
            {
                var popup = new ChooseRespondentMiddleNamePopup(SelectedRespondentMiddleNamePopup)
                {
                    RespondentMiddleNameSelectedCommand = RespondentMiddleNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedRespondentMiddleNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteRespondentMiddleNameSelectedCommand(MasterName firstname)
        {
            SelectedRespondentMiddleNamePopup = firstname;
        }

        //Respondent Middle Name
        private MasterName _selectedRespondentMiddleNamePopup;
        public MasterName SelectedRespondentMiddleNamePopup
        {
            get => _selectedRespondentMiddleNamePopup;
            set
            {
                if (this._selectedRespondentMiddleNamePopup == value) return;
                this._selectedRespondentMiddleNamePopup = value;
                if (_selectedRespondentMiddleNamePopup != null && _selectedRespondentMiddleNamePopup.Name != "None")
                {
                    Registration.MiddleName = _selectedRespondentMiddleNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }

        //Respondent Last Name
        private MasterName _selectedRespondentLastNamePopup;
        public MasterName SelectedRespondentLastNamePopup
        {
            get => _selectedRespondentLastNamePopup;
            set
            {
                if (this._selectedRespondentLastNamePopup == value) return;
                this._selectedRespondentLastNamePopup = value;
                if (_selectedRespondentLastNamePopup != null && _selectedRespondentLastNamePopup.Name != "None")
                {
                    Registration.LastName = _selectedRespondentLastNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }


        public ICommand RespondentLastNameSelectedCommand { get; }

        [RelayCommand]
        private async Task RespondentLastNameShowPopup()
        {
            try
            {
                var popup = new ChooseRespondentLastNamePopup(SelectedRespondentLastNamePopup)
                {
                    RespondentLastNameSelectedCommand = RespondentLastNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedRespondentLastNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteRespondentLastNameSelectedCommand(MasterName firstname)
        {
            SelectedRespondentLastNamePopup = firstname;
        }


        //Mother Fourth Name
        private MasterName _selectedRespondentFourthNamePopup;
        public MasterName SelectedRespondentFourthNamePopup
        {
            get => _selectedRespondentFourthNamePopup;
            set
            {
                if (this._selectedRespondentFourthNamePopup == value) return;
                this._selectedRespondentFourthNamePopup = value;
                if (_selectedRespondentFourthNamePopup != null && _selectedRespondentFourthNamePopup.Name != "None")
                {
                    Registration.OtherNames = _selectedRespondentFourthNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }



        public ICommand RespondentFourthNameSelectedCommand { get; }

        [RelayCommand]
        private async Task RespondentFourthNameShowPopup()
        {
            try
            {
                var popup = new ChooseRespondentFourthNamePopup(SelectedRespondentFourthNamePopup)
                {
                    RespondentFourthNameSelectedCommand = RespondentFourthNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedRespondentFourthNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteRespondentFourthNameSelectedCommand(MasterName firstname)
        {
            SelectedRespondentFourthNamePopup = firstname;
        }



        //First Name
        public ICommand FirstNameSelectedCommand { get; }

        [RelayCommand]
        private async Task FirstNameShowPopup()
        {
            try
            {
                var popup = new ChooseFirstNamePopup(SelectedMasterFirstNamePopup)
                {
                    FirstNameSelectedCommand = FirstNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterFirstNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteFirstNameSelectedCommand(MasterName firstname)
        {
            SelectedMasterFirstNamePopup = firstname;
        }

        private MasterName _selectedMasterFirstNamePopup;
        public MasterName SelectedMasterFirstNamePopup
        {
            get => _selectedMasterFirstNamePopup;
            set
            {
                if (this._selectedMasterFirstNamePopup == value) return;
                this._selectedMasterFirstNamePopup = value;
                if (_selectedMasterFirstNamePopup != null && _selectedMasterFirstNamePopup.Name != "None")
                {
                    Member.FirstName = _selectedMasterFirstNamePopup.Name;
                }
                this.OnPropertyChanged();
            }
        }


        //Middle Name
        public ICommand MiddleNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MiddleNameShowPopup()
        {
            try
            {
                var popup = new ChooseMiddleNamePopup(SelectedMasterMiddleNamePopup)
                {
                    MiddleNameSelectedCommand = MiddleNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterMiddleNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteMiddleNameSelectedCommand(MasterName middlename)
        {
            SelectedMasterMiddleNamePopup = middlename;
        }

        private MasterName _selectedMasterMiddleNamePopup;
        public MasterName SelectedMasterMiddleNamePopup
        {
            get => _selectedMasterMiddleNamePopup;
            set => SetProperty(ref _selectedMasterMiddleNamePopup, value);
        }


        //Last Name
        public ICommand LastNameSelectedCommand { get; }

        [RelayCommand]
        private async Task LastNameShowPopup()
        {
            try
            {
                var popup = new ChooseLastNamePopup(SelectedMasterLastNamePopup)
                {
                    LastNameSelectedCommand = LastNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterLastNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteLastNameSelectedCommand(MasterName lastname)
        {
            SelectedMasterLastNamePopup = lastname;
        }

        private MasterName _selectedMasterLastNamePopup;
        public MasterName SelectedMasterLastNamePopup
        {
            get => _selectedMasterLastNamePopup;
            set => SetProperty(ref _selectedMasterLastNamePopup, value);
        }


        // Fourth Name
        public ICommand FourthNameSelectedCommand { get; }

        [RelayCommand]
        private async Task FourthNameShowPopup()
        {
            try
            {
                var popup = new ChooseFourthNamePopup(SelectedMasterFourthNamePopup)
                {
                    FourthNameSelectedCommand = FourthNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterFourthNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteFourthNameSelectedCommand(MasterName fourthname)
        {
            SelectedMasterFourthNamePopup = fourthname;
        }

        private MasterName _selectedMasterFourthNamePopup;
        public MasterName SelectedMasterFourthNamePopup
        {
            get => _selectedMasterFourthNamePopup;
            set => SetProperty(ref _selectedMasterFourthNamePopup, value);
        }

        public ICommand CaptureICCPhotoCommand { get; }

        public ICommand CapturePassportPhotoCommand { get; }


        private async void DoCapturePassportPhoto()
        {
            try
            {
                var passportphoto = await MediaPicker.CapturePhotoAsync();

                PassportPhotoImagePath = await LoadPhotoAsync(passportphoto);

                Console.WriteLine($"CapturePhotoAsync COMPLETED: {PassportPhotoImagePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CapturePhotoAsync THREW: {ex.Message}");
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedPhoneOwnership
        {
            get => PhoneNumberOwnership;
            set => SetProperty(ref PhoneNumberOwnership, value);
        }

        private async void DoCaptureICCPhoto()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();

                IdentificationImagePath = await LoadPhotoAsync(photo);

                Console.WriteLine($"CapturePhotoAsync COMPLETED: {IdentificationImagePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CapturePhotoAsync THREW: {ex.Message}");
            }
        }

        // calculate Age
        private static int CalculateAge(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Now) // Prevent future dates
                return 0;

            var today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;

            // Adjust if the birthday hasn't occurred this year
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        private static int CalculateAgeInMonths(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Now) // Prevent future dates
                return 0;

            var today = DateTime.Today;

            int months = (today.Year - dateOfBirth.Year) * 12 + today.Month - dateOfBirth.Month;

            // Adjust if the current day is before the birth day
            if (today.Day < dateOfBirth.Day)
            {
                months--;
            }

            return Math.Max(0, months); // Ensure it's not negative
        }



        private bool isFingerMissingLeftHand = true;

        public bool IsFingerMissingLeftHand
        {
            set => SetProperty(ref isFingerMissingLeftHand, value);
            get => isFingerMissingLeftHand;
        }

        private bool isFingerMissingRightHand = true;

        public bool IsFingerMissingRightHand
        {
            set => SetProperty(ref isFingerMissingRightHand, value);
            get => isFingerMissingRightHand;
        }

        private bool isFingerMissingBothHands = true;
        public bool IsFingerMissingBothHands
        {
            set => SetProperty(ref isFingerMissingBothHands, value);
            get => isFingerMissingBothHands;
        }

        private bool isEdit;

        public bool IsEdit
        {
            set => SetProperty(ref isEdit, value);
            get => isEdit;
        }



        private Registration _registration;
        public Registration Registration
        {
            get => _registration;
            set
            {
                if (_registration != value)
                {
                    _registration = value;
                    OnPropertyChanged(nameof(Registration));
                }
            }
        }


        private RegistrationMember _member;
        public RegistrationMember Member
        {
            get => _member;
            set
            {
                if (_member != value)
                {
                    _member = value;
                    OnPropertyChanged(nameof(Member));
                }
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanOptions
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanSchoolOptions
        {
            get => BooleanSchoolsAnswers;
            set => SetProperty(ref BooleanSchoolsAnswers, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberWorkedOwnActivities
        {
            get => OwnHouseholdActivitiesAnswers;
            set => SetProperty(ref OwnHouseholdActivitiesAnswers, value);
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedTypesOfDisability
        {
            get => DisabilityTypes;
            set => SetProperty(ref DisabilityTypes, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedParentResidenceOptions
        {
            get => ParentResidence;
            set => SetProperty(ref ParentResidence, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMainAplicantConseNote
        {
            get => MainApplicantConsentNote;
            set => SetProperty(ref MainApplicantConsentNote, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedConsentReasonsOptions
        {
            get => ConsentReasons;
            set => SetProperty(ref ConsentReasons, value);
        }



        private bool isConsentNotGranted;
        public bool IsConsentNotGranted
        {
            get => isConsentNotGranted;
            set
            {
                SetProperty(ref isConsentNotGranted, value);
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedEmploymentActivities
        {
            get => EmploymentActivities;
            set => SetProperty(ref EmploymentActivities, value);
        }


        private string passportPhotoImagePath;

        public string PassportPhotoImagePath
        {
            get => passportPhotoImagePath;

            set
            {
                SetProperty(ref passportPhotoImagePath, value);
                PassportHasPhoto = !string.IsNullOrEmpty(value);
            }
        }


        private string identificationImagePath;

        public string IdentificationImagePath
        {
            get => identificationImagePath;

            set
            {
                SetProperty(ref identificationImagePath, value);
                ICCHasPhoto = !string.IsNullOrEmpty(value);
            }
        }


        private bool _missingRightRingFinger = true;
        public bool MissingRightRingFinger
        {
            get => _missingRightRingFinger;
            set => SetProperty(ref _missingRightRingFinger, value);
        }

        private bool _missingRightPinkyFinger = true;
        public bool MissingRightPinkyFinger
        {
            get => _missingRightPinkyFinger = true;
            set => SetProperty(ref _missingRightPinkyFinger, value);
        }


        private bool _missingRightMiddleFinger = true;
        public bool MissingRightMiddleFinger
        {
            get => _missingRightMiddleFinger;
            set => SetProperty(ref _missingRightMiddleFinger, value);
        }

        private bool _missingRightIndexFinger = true;
        public bool MissingRightIndexFinger
        {
            get => _missingRightIndexFinger;
            set => SetProperty(ref _missingRightIndexFinger, value);
        }

        private bool _missingRightThumbFinger = true;
        public bool MissingRightThumbFinger
        {
            get => _missingRightThumbFinger;
            set => SetProperty(ref _missingRightThumbFinger, value);
        }




        private bool _missingLeftRingFinger = true;
        public bool MissingLeftRingFinger
        {
            get => _missingLeftRingFinger;
            set => SetProperty(ref _missingLeftRingFinger, value);
        }

        private bool _missingLeftPinkyFinger = true;
        public bool MissingLeftPinkyFinger
        {
            get => _missingLeftPinkyFinger;
            set => SetProperty(ref _missingLeftPinkyFinger, value);
        }


        private bool _missingLeftMiddleFinger = true;
        public bool MissingLeftMiddleFinger
        {
            get => _missingLeftMiddleFinger;
            set => SetProperty(ref _missingLeftMiddleFinger, value);
        }

        private bool _missingLeftIndexFinger = true;
        public bool MissingLeftIndexFinger
        {
            get => _missingLeftIndexFinger;
            set => SetProperty(ref _missingLeftIndexFinger, value);
        }

        private bool _missingLeftThumbFinger = true;
        public bool MissingLeftThumbFinger
        {
            get => _missingLeftThumbFinger;
            set => SetProperty(ref _missingLeftThumbFinger, value);
        }



        private bool _passportHasPhoto;
        public bool PassportHasPhoto
        {
            get => _passportHasPhoto;
            set => SetProperty(ref _passportHasPhoto, value);
        }


        private bool _iccHasPhoto;
        public bool ICCHasPhoto
        {
            get => _iccHasPhoto;
            set => SetProperty(ref _iccHasPhoto, value);
        }

        private bool _isHead;
        public bool Ishead
        {
            get => _isHead;
            set => SetProperty(ref _isHead, value);
        }

        private bool _isPregnantWoman;
        public bool IsPreganantWoman
        {
            get => _isPregnantWoman;
            set => SetProperty(ref _isPregnantWoman, value);
        }

        private int actualAgeInYears;
        public int ActualAgeInYears
        {
            get => actualAgeInYears;
            set
            {
                if (actualAgeInYears == value) return;

                actualAgeInYears = value;

                if (actualAgeInYears < 1)
                {
                    memberAgeInYears = actualAgeInYears;

                    var today = DateTime.Now.Date;
                    if (SelectedMonth != null && SelectedMonth.Code != "0" && SelectedIsExactBirthDate.Code == "No")
                    {
                        int selectedMonth = Convert.ToInt32(SelectedMonth.Code); // Month (1-12)
                        var dateobirth = new DateTime(today.Year, selectedMonth, 15);
                        int year = today.Year;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (selectedMonth > today.Month)
                        {
                            year -= 1;
                        }

                        int day = 15;
                        // Ensure day is valid in the selected month (in case the day changes later)
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        var dateOfBirth = new DateTime(year, selectedMonth, day);
                        DateOfBirth = dateOfBirth;
                        MemberAgeInMonths = CalculateAgeInMonths(dateOfBirth);

                    }

                    if (SelectedMonth != null && SelectedMonth.Code == "0" && SelectedIsExactBirthDate.Code == "No" && MemberAgeInMonths > 0)
                    {
                        MemberAgeInMonths = Convert.ToInt32(MemberAgeInMonths);
                        int months = Convert.ToInt32(MemberAgeInMonths);
                        int selectedMonth = today.Month;
                        var dateobirth = new DateTime(today.Year, selectedMonth, 15);
                        int year = today.Year;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (selectedMonth > today.Month)
                        {
                            year -= 1;
                        }

                        int day = 15;
                        // Ensure day is valid in the selected month (in case the day changes later)
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        DateOfBirth = today.AddMonths(-months);
                    }

                    IsAgeBelowOne = true;
                }
                else
                {

                    var today = DateTime.Now.Date;
                    if (actualAgeInYears > 0)
                    {
                        if (SelectedMonth != null && SelectedMonth.Code != "0" && SelectedIsExactBirthDate.Code == "No")
                        {
                            int selectedMonth = Convert.ToInt32(SelectedMonth.Code);
                            int years = Convert.ToInt32(actualAgeInYears);
                            int day = 15;

                            int birthYear = today.Year - years;

                            // If selected month is after the current month, subtract one more year
                            if (selectedMonth > today.Month)
                            {
                                birthYear -= 1;
                            }

                            // Ensure day is valid for the selected month and year
                            int daysInMonth = DateTime.DaysInMonth(birthYear, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth;
                            }

                            DateOfBirth = new DateTime(birthYear, selectedMonth, day);
                        }
                        if (SelectedMonth != null && SelectedMonth.Code == "0" && SelectedIsExactBirthDate.Code == "No")
                        {
                            int selectedMonth = 7;
                            int years = Convert.ToInt32(actualAgeInYears);
                            int day = 15;

                            int birthYear = today.Year - years;

                            // If selected month is after the current month, subtract one more year
                            if (selectedMonth > today.Month)
                            {
                                birthYear -= 1;
                            }

                            // Ensure day is valid for the selected month and year
                            int daysInMonth = DateTime.DaysInMonth(birthYear, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth;
                            }

                            DateOfBirth = new DateTime(birthYear, selectedMonth, day);
                        }
                        else
                        {
                            int years = Convert.ToInt32(actualAgeInYears);
                            int selectedMonth = today.Month;
                            int day = 15;
                            int birthYear = today.Year - years;
                            // If selected month is after the current month, subtract one more year
                            if (selectedMonth > today.Month)
                            {
                                birthYear -= 1;
                            }

                            // Ensure day is valid for the selected month and year
                            int daysInMonth = DateTime.DaysInMonth(birthYear, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth;
                            }

                            DateOfBirth = today.AddYears(-years);
                        }
                    }

                    // Check pregnancy conditions safely
                    if (actualAgeInYears > 12 && IsFemale && actualAgeInYears <= 49)
                    {
                        IsPreganantWoman = true;
                        IsLactatingWoman = true;
                    }
                    else
                    {
                        IsPreganantWoman = false;
                        IsLactatingWoman = false;
                    }


                    IsAgeBelowOne = false;
                }

                OnPropertyChanged();
            }
        }

        private bool memberDoesntKnowMonthOfBirth;
        public bool MemberDoesntKnowMonthOfBirth
        {
            get => memberDoesntKnowMonthOfBirth;
            set
            {
                if (this.memberDoesntKnowMonthOfBirth == value) return;
                this.memberDoesntKnowMonthOfBirth = value;

                this.OnPropertyChanged();
            }
        }


        private int memberAgeInYears;
        public int MemberAgeInYears
        {
            get => memberAgeInYears;
            set
            {
                if (this.memberAgeInYears == value) return;
                this.memberAgeInYears = value;
                if (memberAgeInYears < 1)
                {
                    IsAgeBelowOne = true;
                }
                else
                {
                    IsAgeBelowOne = false;
                }
                this.OnPropertyChanged();
            }
        }

        private int memberAgeInMonths;
        public int MemberAgeInMonths
        {
            get => memberAgeInMonths;
            set
            {
                if (this.memberAgeInMonths == value) return;
                this.memberAgeInMonths = value;
                if (memberAgeInMonths != null && memberAgeInMonths > 0 && SelectedIsExactBirthDate.Code == "No")
                {
                    if (SelectedMonth != null && SelectedMonth.Code != "0")
                    {
                        int selectedMonth = Convert.ToInt32(SelectedMonth.Code); // should be 1-12
                        int months = Convert.ToInt32(memberAgeInMonths);
                        var today = DateTime.Now.Date;
                        var correctDateOfBirth = today.AddMonths(-months);

                        int year = correctDateOfBirth.Year;
                        int day = 15;

                        // Validate that the day exists in the selected month
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth; // fallback to the last valid day of the month
                        }

                        DateOfBirth = new DateTime(year, selectedMonth, day);

                    }
                    else
                    {
                        var today = DateTime.Now.Date;
                        int months = Convert.ToInt32(memberAgeInMonths);
                        var correctDateOfBirth = today.AddMonths(-months);
                        int selectedMonth = correctDateOfBirth.Month;
                        int year = correctDateOfBirth.Year;
                        int day = 15;

                        // Validate that the day exists in the selected month
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth; // fallback to the last valid day of the month
                        }

                        DateOfBirth = new DateTime(year, selectedMonth, day);
                    }

                    Member.AgeInMonths = memberAgeInMonths;
                }

                this.OnPropertyChanged();
            }
        }


        private DateTime? dateOfBirth = null;
        public DateTime? DateOfBirth
        {
            get => dateOfBirth;
            set
            {
                if (dateOfBirth == value) return;


                dateOfBirth = value;

                if (value == null)
                {
                    MemberAgeInMonths = 0;
                    Member.AgeInYears = 0;
                    Member.ActualAgeInYears = 0;
                    ActualAgeInYears = 0;
                    OnPropertyChanged();
                    return;
                }

                var today = DateTime.Today;

                int memberAge = DateOfBirth.HasValue ? CalculateAge(DateOfBirth.Value) : 0;

                // Age in months if under 1 year and exact DOB is known
                if (SelectedIsExactBirthDate?.Code == "Yes" && memberAge < 1)
                {
                    MemberAgeInMonths = DateOfBirth.HasValue ? CalculateAgeInMonths(DateOfBirth.Value) : 0;
                    Member.AgeInMonths = MemberAgeInMonths;
                    ActualAgeInYears = 0;
                }
                else
                {
                    MemberAgeInMonths = 0;
                }

                // Update age fields
                if (memberAge > 0)
                {
                    Member.ActualAgeInYears = memberAge;
                    Member.AgeInYears = memberAge;
                    ActualAgeInYears = memberAge;
                }

                // Age-based flags
                IsAgeBelowOne = (memberAge == 0);
                // AllowPassportPhotoCapture = (memberAge >= 12);
                IsEducationCheck = (memberAge >= 3);
                IsEmploymentCheck = (memberAge >= 10);
                Is10AndOver = (memberAge >= 10);
                IsOver5 = (memberAge >= 5);
                IsNotOver5 = (memberAge < 5);
                IsOver12 = (memberAge >= 12);
                IsOver16 = (memberAge >= 16);

                // Women conditions (12–49 years)
                Is49YearsAndBelow = memberAge <= 49;
                IsOver3 = memberAge >= 3;

                if (IsOver12 && IsFemale && Is49YearsAndBelow)
                {
                    IsPreganantWoman = true;
                    IsLactatingWoman = true;
                }
                else
                {
                    IsPreganantWoman = false;
                    IsLactatingWoman = false;
                }

                OnPropertyChanged();
            }
        }

        public bool Is10AndOver
        {
            get { return is10AndOver; }
            set
            {
                SetProperty(ref is10AndOver, value);
            }
        }


        public bool IsNotOver5
        {
            get => isNotOver5;
            set
            {
                SetProperty(ref isNotOver5, value);
            }
        }

        private bool isEducationCheck;
        public bool IsEducationCheck
        {
            get => isEducationCheck;
            set => SetProperty(ref isEducationCheck, value);

        }

        private bool isHealthCheck;
        public bool IsHealthCheck
        {
            get => isHealthCheck;
            set => SetProperty(ref isHealthCheck, value);
        }

        private bool isEmploymentCheck;
        public bool IsEmploymentCheck
        {
            get => isEmploymentCheck;
            set => SetProperty(ref isEmploymentCheck, value);
        }

        private List<FamilyTreeNode> _familyTreeRoots;
        public List<FamilyTreeNode> FamilyTreeRoots
        {
            get => _familyTreeRoots;
            set => SetProperty(ref _familyTreeRoots, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberFacialConseNote
        {
            get => MemberFacialConsentNote;
            set => SetProperty(ref MemberFacialConsentNote, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberFingerprintConseNote
        {
            get => MemberFingerprintConsentNote;
            set => SetProperty(ref MemberFingerprintConsentNote, value);
        }
        public bool IsNotOver12
        {
            get => isNotOver12;
            set
            {
                if (SetProperty(ref isNotOver12, value))
                    isOver12 = !isNotOver12;
            }
        }

        public bool HasOtherRelationship
        {
            get { return hasOtherRelationship; }
            set { SetProperty(ref hasOtherRelationship, value); }
        }
        public bool IsOver5
        {
            get { return isOver5; }
            set { SetProperty(ref isOver5, value); }
        }

        private bool isOver3;
        public bool IsOver3
        {
            get { return isOver3; }
            set { SetProperty(ref isOver3, value); }
        }

        public bool IsOver12
        {
            get { return isOver12; }
            set { SetProperty(ref isOver12, value); }
        }


        private bool is49YearsAndBelow;
        public bool Is49YearsAndBelow
        {
            get { return is49YearsAndBelow; }
            set { SetProperty(ref is49YearsAndBelow, value); }
        }

        public bool IsOver16
        {
            get { return isOver16; }
            set { SetProperty(ref isOver16, value); }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedCurrentSchoolLevel
        {
            get => CurrentSchoolLevel;
            set => SetProperty(ref CurrentSchoolLevel, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedSector
        {
            get => Sector;
            set => SetProperty(ref Sector, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedRelationship
        {
            get => Relationships;
            set => SetProperty(ref Relationships, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedMaritalStatus
        {
            get => MaritalStatus;
            set => SetProperty(ref MaritalStatus, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedGender
        {
            get => Gender;
            set => SetProperty(ref Gender, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMonths
        {
            get => Months;
            set => SetProperty(ref Months, value);
        }
        public ObservableRangeCollection<RegistrationMember> LoadedMemberMothers
        {
            get => MemberMother;
            set => SetProperty(ref MemberMother, value);
        }

        public ObservableRangeCollection<RegistrationMember> LoadedMemberFathers
        {
            get => MemberFather;
            set => SetProperty(ref MemberFather, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityType
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
        }
        public ObservableRangeCollection<Programme> LoadedProgrammes
        {
            get => Programmes;
            set => SetProperty(ref Programmes, value);
        }

        public ObservableRangeCollection<RegistrationPeriod> LoadedRegistrationPeriods
        {
            get => RegistrationPeriods;
            set => SetProperty(ref RegistrationPeriods, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHighestAcademicLevel
        {
            get => AttendedHighestAcademicLevel;
            set => SetProperty(ref AttendedHighestAcademicLevel, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberSectors
        {
            get => MemberWorkSectors;
            set => SetProperty(ref MemberWorkSectors, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedAgriculturalActivities
        {
            get => AgriculturalActivities;
            set => SetProperty(ref AgriculturalActivities, value);
        }
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedAllFingers
        {
            get => AllAvaillableFingers;
            set => SetProperty(ref AllAvaillableFingers, value);
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedAllHands
        {
            get => AllAvaillableHands;
            set => SetProperty(ref AllAvaillableHands, value);
        }



        public ObservableCollection<SystemCodeDetail> GetSelectedMissingFingers()
        {
            var selected = LoadedAllFingers
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        public ObservableCollection<SystemCodeDetail> GetSelectedHands()
        {
            var selected = LoadedAllHands
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        public bool IsMotherResident
        {
            get => isMotherResident;
            set { SetProperty(ref isMotherResident, value); }
        }


        public bool isApplicantNotConsented;
        public bool IsApplicantNotConsented
        {
            get => isApplicantNotConsented;
            set { SetProperty(ref isApplicantNotConsented, value); }
        }


        public bool isApplicantConsentedOther;
        public bool IsApplicantConsentedOther
        {
            get => isApplicantConsentedOther;
            set { SetProperty(ref isApplicantConsentedOther, value); }
        }

        public bool _isMotherNotResident;
        public bool IsMotherNotResident
        {
            get => _isMotherNotResident;
            set { SetProperty(ref _isMotherNotResident, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMainApplciantConsentReasons
        {
            get => MainApplicantConsentNoteReasons;
            set => SetProperty(ref MainApplicantConsentNoteReasons, value);
        }


        private bool isNotExactDateOfBirth;
        public bool IsNotExactDateOfBirth
        {
            get => isNotExactDateOfBirth;
            set { SetProperty(ref isNotExactDateOfBirth, value); }
        }

        private bool hasDisbality;
        public bool HasDisbality
        {
            get => hasDisbality;
            set { SetProperty(ref hasDisbality, value); }
        }


        private bool ageisBelowZero;
        public bool AgeIsBelowZero
        {
            get => ageisBelowZero;
            set { SetProperty(ref ageisBelowZero, value); }
        }

        private bool isExactDateOfBirth;
        public bool IsExactDateOfBirth
        {
            get => isExactDateOfBirth;
            set { SetProperty(ref isExactDateOfBirth, value); }
        }

        private bool isHouseholdRespodentNotProvided;
        public bool IsHouseholdRespodentNotProvided
        {
            get => isHouseholdRespodentNotProvided;
            set { SetProperty(ref isHouseholdRespodentNotProvided, value); }
        }

        private bool isAgeBelowOne;
        public bool IsAgeBelowOne
        {
            get => isAgeBelowOne;
            set { SetProperty(ref isAgeBelowOne, value); }
        }

        public bool IsEmptyMotherResident
        {
            get => isEmptyMotherResident;
            set { SetProperty(ref isEmptyMotherResident, value); }
        }
        public bool IsEmptyFatherResident
        {
            get => isEmptyFatherResident;
            set { SetProperty(ref isEmptyFatherResident, value); }
        }
        public bool IsFatherResident
        {
            get => isFatherResident;
            set { SetProperty(ref isFatherResident, value); }
        }
        public bool IsAttendingSchool
        {
            get => isAttendingSchool;
            set { SetProperty(ref isAttendingSchool, value); }
        }
        public bool NeedsPrenatalCare
        {
            get => needsPrenatalCare;
            set { SetProperty(ref needsPrenatalCare, value); }
        }

        public bool HasBothHands
        {
            get => hasbothhands;
            set { SetProperty(ref hasbothhands, value); }
        }

        public bool HasMissingFinger
        {
            get => hasmissingFinger;
            set { SetProperty(ref hasmissingFinger, value); }
        }

        public bool IsEverAttendedchool
        {
            get => isEverAttendedSchool;
            set { SetProperty(ref isEverAttendedSchool, value); }
        }
        public bool IsHighestEducationalLevel
        {
            get => highestEducationalLevel;
            set { SetProperty(ref highestEducationalLevel, value); }
        }

        public bool HasSufferedMalnutrition
        {
            get => hasSufferedMulnutrition;
            set { SetProperty(ref hasSufferedMulnutrition, value); }
        }
        public bool IsLactatingWoman
        {
            get => islactatingWoman;
            set { SetProperty(ref islactatingWoman, value); }
        }
        public bool IsFemale
        {
            get => isFemale;
            set { SetProperty(ref isFemale, value); }
        }

        private bool isNotHouseholdGuardian = true;
        public bool IsNotHouseholdGuardian
        {
            get => isNotHouseholdGuardian;
            set { SetProperty(ref isNotHouseholdGuardian, value); }
        }

        private bool isHouseholdGuardian;
        public bool IsHouseholdGuardian
        {
            get => isHouseholdGuardian;
            set { SetProperty(ref isHouseholdGuardian, value); }
        }

        public bool IsHouseholdHead
        {
            get => isHouseholdHead;
            set { SetProperty(ref isHouseholdHead, value); }
        }


        private bool isNotHouseholdHead = true;
        public bool IsNotHouseholdHead
        {
            get => isNotHouseholdHead;
            set { SetProperty(ref isNotHouseholdHead, value); }
        }

        public bool IsHouseholdApplicant
        {
            get => isHouseholdApplicant;
            set { SetProperty(ref isHouseholdApplicant, value); }
        }

        public bool IsICCDocumentType
        {
            get => isICCDocumentType;
            set { SetProperty(ref isICCDocumentType, value); }
        }

        private bool isNoneIdentityType;

        public bool IsNoneIdentityType
        {
            get => isNoneIdentityType;
            set { SetProperty(ref isNoneIdentityType, value); }
        }

        private bool canBeAlternateHouseholdHead;

        public bool CanBeAlternateHouseholdHead
        {
            get => canBeAlternateHouseholdHead;
            set { SetProperty(ref canBeAlternateHouseholdHead, value); }
        }


        private bool allowIdentityPhotoCapture;

        public bool AllowIdentityPhotoCapture
        {
            get => allowIdentityPhotoCapture;
            set { SetProperty(ref allowIdentityPhotoCapture, value); }
        }


        private bool allowIPassportPhotoCapture;

        public bool AllowPassportPhotoCapture
        {
            get => allowIPassportPhotoCapture;
            set { SetProperty(ref allowIPassportPhotoCapture, value); }
        }

        private bool _membercannotwrite;

        public bool MemberCannotWrite
        {
            get => _membercannotwrite;
            set { SetProperty(ref _membercannotwrite, value); }

        }

        public bool HasWorked30Days
        {
            get => hasworked30Days;
            set { SetProperty(ref hasworked30Days, value); }

        }
        private bool _hasNoJobAbsentLast7Days;
        public bool HasNoJobAbsentLast7Days
        {
            get => _hasNoJobAbsentLast7Days;
            set { SetProperty(ref _hasNoJobAbsentLast7Days, value); }

        }

        private bool _hasJobAbsentLast7Days;
        public bool HasJobAbsentLast7Days
        {
            get => _hasJobAbsentLast7Days;
            set { SetProperty(ref _hasJobAbsentLast7Days, value); }

        }


        bool _isselected;
        public bool IsSelected
        {
            get
            {
                return _isselected;
            }
            set
            {
                _isselected = value;
                var mothermemberSerialNumber = GetSelectedFemaleHouseholdMember();
                if (mothermemberSerialNumber.Any())
                {
                    if (mothermemberSerialNumber.Count() > 1)
                    {
                        App.Current.MainPage.DisplayAlert(title: "Sorry, Only one Serial Number", message: "You are only allowed to select one Serial Number", "OK");
                    }
                }
            }
        }
        public bool NotWorked7Days
        {
            get => notworked7Days;
            set { SetProperty(ref notworked7Days, value); }
        }

        public bool IsLookingforJob
        {
            get => islookingforJob;
            set { SetProperty(ref islookingforJob, value); }
        }

        private bool isAgricultureActivity;
        public bool IsAgricultureActivity
        {
            get => isAgricultureActivity;
            set { SetProperty(ref isAgricultureActivity, value); }
        }


        private SystemCodeDetail _selectedIsMotherResident;
        public SystemCodeDetail SelectedIsMotherResident
        {
            get => _selectedIsMotherResident;
            set
            {
                if (this._selectedIsMotherResident == value) return;
                this._selectedIsMotherResident = value;
                if (_selectedIsMotherResident != null && _selectedIsMotherResident.Code == "Yes")
                {

                    IsMotherResident = _selectedIsMotherResident.Code == "Yes";
                    IsMotherNotResident = false;
                }
                else
                {
                    if (SelectedRelationship != null && SelectedRelationship.Code == "Self")
                    {
                        IsMotherResident = false;
                        IsMotherNotResident = true;
                    }
                    else
                    {
                        IsMotherResident = false;
                        IsMotherNotResident = false;
                    }

                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedApplicantConsentNote;
        public SystemCodeDetail SelectedApplicantConsentNote
        {
            get => _selectedApplicantConsentNote;
            set
            {
                if (this._selectedApplicantConsentNote == value) return;
                this._selectedApplicantConsentNote = value;
                if (_selectedApplicantConsentNote != null && _selectedApplicantConsentNote.Code == "No")
                {
                    IsApplicantNotConsented = true;
                }
                else
                {
                    IsApplicantNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedWorkedInYear;

        private SystemCodeDetail _selectedMonthActivity;

        public SystemCodeDetail SelectedMonthActivity
        {
            get => _selectedMonthActivity;
            set
            {
                if (this._selectedMonthActivity == value) return;
                this._selectedMonthActivity = value;
                if (SelectedSector != null && SelectedSector.Code == "Agriculture"
                    && (_selectedMonthActivity != null && _selectedMonthActivity.Code == "OwnBusiness"
                   || _selectedMonthActivity.Code == "FamilyMemberBusiness"))
                {
                    IsWorkingReasonRequired = true;
                }
                else
                {
                    IsWorkingReasonRequired = false;
                }
                this.OnPropertyChanged();
            }
        }



        private SystemCodeDetail _selectedApplicantNominatedHHHead;

        public SystemCodeDetail SelectedApplicantNominatedHHHead
        {
            get => _selectedApplicantNominatedHHHead;
            set
            {
                if (this._selectedApplicantNominatedHHHead == value) return;
                this._selectedApplicantNominatedHHHead = value;

                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedConsentReasons;

        public SystemCodeDetail SelectedConsentReasons
        {
            get => _selectedConsentReasons;
            set
            {
                if (this._selectedConsentReasons == value) return;
                this._selectedConsentReasons = value;
                if (_selectedConsentReasons != null && _selectedConsentReasons.Code == "Others")
                {
                    IsApplicantConsentedOther = _selectedConsentReasons.Code == "Others";
                }
                else
                {
                    IsApplicantConsentedOther = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedReceivedPrenatalCare;

        public SystemCodeDetail SelectedReceivedPrenatalCare
        {
            get => _selectedReceivedPrenatalCare;
            set
            {
                if (this._selectedReceivedPrenatalCare == value) return;
                this._selectedReceivedPrenatalCare = value;
                this.OnPropertyChanged();
            }
        }

        private RegistrationMember _selectedMemberMother;

        public RegistrationMember SelectedMemberMother
        {
            get => _selectedMemberMother;
            set
            {
                if (this._selectedMemberMother == value) return;
                this._selectedMemberMother = value;
                this.OnPropertyChanged();
            }
        }

        private RegistrationMember _selectedMemberFather;

        public RegistrationMember SelectedMemberFather
        {
            get => _selectedMemberFather;
            set
            {
                if (this._selectedMemberFather == value) return;
                this._selectedMemberFather = value;
                this.OnPropertyChanged();
            }
        }



        private SystemCodeDetail _selectedReceivedTreatment;

        public SystemCodeDetail SelectedReceivedTreatment
        {
            get => _selectedReceivedTreatment;
            set
            {
                if (this._selectedReceivedTreatment == value) return;
                this._selectedReceivedTreatment = value;

                this.OnPropertyChanged();
            }
        }

        private ObservableCollection<RegistrationMember> GetSelectedFemaleHouseholdMember()
        {
            var selected = LoadedFemaleHouseholdMembers
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<RegistrationMember>(selected);
        }

        private ObservableCollection<RegistrationMember> GetSelectedMaleHouseholdMember()
        {
            var selected = LoadedMaleHouseholdMembers
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<RegistrationMember>(selected);
        }

        public ObservableRangeCollection<SelectableItemWrapper<RegistrationMember>> LoadedFemaleHouseholdMembers
        {
            get { return _femalehouseholdMembers; }
            set => SetProperty(ref _femalehouseholdMembers, value);
        }

        public ObservableRangeCollection<SelectableItemWrapper<RegistrationMember>> LoadedMaleHouseholdMembers
        {
            get { return _malehouseholdMembers; }
            set => SetProperty(ref _malehouseholdMembers, value);
        }


        private SystemCodeDetail _selectedIsFatherResident;

        public SystemCodeDetail SelectedIsFatherResident
        {
            get => _selectedIsFatherResident;
            set
            {
                if (this._selectedIsFatherResident == value) return;
                this._selectedIsFatherResident = value;
                if (_selectedIsFatherResident != null && _selectedIsFatherResident.Code == "Yes")
                {
                    IsFatherResident = _selectedIsFatherResident.Code == "Yes";
                }
                else
                {
                    IsFatherResident = false;
                }

                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedIsAttendingSchool;

        public SystemCodeDetail SelectedIsAttendingSchool
        {
            get => _selectedIsAttendingSchool;
            set
            {
                if (this._selectedIsAttendingSchool == value) return;
                this._selectedIsAttendingSchool = value;
                if (_selectedIsAttendingSchool != null)
                {
                    if (_selectedIsAttendingSchool.Code == "YESBOTH" || _selectedIsAttendingSchool.Code == "YesNonQuranic")
                    {

                        IsAttendingSchool = true;
                        IsHighestEducationalLevel = false;
                    }
                    else
                    {
                        IsAttendingSchool = false;
                    }

                    if (_selectedIsAttendingSchool.Code == "No")
                    {
                        IsEverAttendedchool = true;
                    }
                    else
                    {
                        IsEverAttendedchool = false;
                    }

                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedHouseholdMemberIsRespondent;
        public SystemCodeDetail SelectedHouseholdMemberIsRespondent
        {
            get => _selectedHouseholdMemberIsRespondent;
            set
            {
                if (this._selectedHouseholdMemberIsRespondent == value) return;
                this._selectedHouseholdMemberIsRespondent = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHaveBothHands;

        public SystemCodeDetail SelectedHaveBothHands
        {
            get => _selectedHaveBothHands;
            set
            {
                if (this._selectedHaveBothHands == value) return;
                this._selectedHaveBothHands = value;
                if (_selectedHaveBothHands != null && _selectedHaveBothHands.Code == "Yes")
                {
                    HasBothHands = _selectedHaveBothHands.Code == "Yes";
                }
                else
                {
                    HasBothHands = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHaveMissingFinger;

        public SystemCodeDetail SelectedHaveMissingFinger
        {
            get => _selectedHaveMissingFinger;
            set
            {
                if (this._selectedHaveMissingFinger == value) return;
                this._selectedHaveMissingFinger = value;
                if (_selectedHaveMissingFinger != null && _selectedHaveMissingFinger.Code == "Yes")
                {
                    HasMissingFinger = _selectedHaveMissingFinger.Code == "Yes";
                }
                else
                {
                    HasMissingFinger = false;
                }
                this.OnPropertyChanged();
            }
        }

        private bool isMemberConsentReasonsOther = false;
        public bool IsMemberConsentReasonsOther
        {
            get => isMemberConsentReasonsOther;
            set { SetProperty(ref isMemberConsentReasonsOther, value); }
        }


        private SystemCodeDetail _selectedMemberConsentReasons;
        public SystemCodeDetail SelectedMemberConsentReasons
        {
            get => _selectedMemberConsentReasons;
            set
            {
                if (this._selectedMemberConsentReasons == value) return;
                this._selectedMemberConsentReasons = value;
                if (_selectedMemberConsentReasons != null && _selectedMemberConsentReasons.Code == "Others")
                {

                    IsMemberConsentReasonsOther = true;
                }
                else
                {
                    IsMemberConsentReasonsOther = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMemberConsentNote;
        public SystemCodeDetail SelectedMemberConsentNote
        {
            get => _selectedMemberConsentNote;
            set
            {
                if (this._selectedMemberConsentNote == value) return;
                this._selectedMemberConsentNote = value;
                if (_selectedMemberConsentNote != null && _selectedMemberConsentNote.Code == "No")
                {
                    IsMemberNotConsented = _selectedMemberConsentNote.Code == "No";
                    IsConsentApplicantBiometric = false;
                }
                else
                {
                    IsConsentApplicantBiometric = true;
                    IsMemberNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }


        private bool _isMemberNotConsented;
        public bool IsMemberNotConsented
        {
            get => _isMemberNotConsented;
            set => SetProperty(ref _isMemberNotConsented, value);
        }

        private bool _isConsentApplicantBiometric;
        public bool IsConsentApplicantBiometric
        {
            get => _isConsentApplicantBiometric;
            set => SetProperty(ref _isConsentApplicantBiometric, value);
        }

        private SystemCodeDetail _selectedPregnantLactatingMother;

        public SystemCodeDetail SelectedPregnantLactating
        {
            get => _selectedPregnantLactatingMother;
            set
            {
                if (this._selectedPregnantLactatingMother == value) return;
                this._selectedPregnantLactatingMother = value;
                if (_selectedPregnantLactatingMother != null && _selectedPregnantLactatingMother.Code == "Yes")
                {
                    NeedsPrenatalCare = IsNotOver5 = _selectedPregnantLactatingMother.Code == "Yes";
                }
                else
                {
                    NeedsPrenatalCare = IsNotOver5 = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedSector;

        public SystemCodeDetail SelectedSector
        {
            get => _selectedSector;
            set
            {
                if (this._selectedSector == value) return;
                this._selectedSector = value;
                if (_selectedSector != null && _selectedSector.Code == "Other")
                {
                    OtherTypeOfSector = value != null && value.Code == "Other";
                }
                else
                {
                    OtherTypeOfSector = false;
                }

                if (_selectedSector != null && _selectedSector.Code == "Agriculture")
                {
                    IsAgricultureActivity = true;
                }
                else
                {
                    IsAgricultureActivity = false;
                }
                if (_selectedSector != null && _selectedSector.Code == "Agriculture"
                    && (SelectedMonthActivity.Code == "OwnBusiness" || SelectedMonthActivity.Code == "FamilyMemberBusiness"))
                {
                    IsWorkingReasonRequired = true;
                }
                else
                {
                    IsWorkingReasonRequired = false;
                }


                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedYearActivity;

        public SystemCodeDetail SelectedYearActivity
        {
            get => _selectedYearActivity;
            set
            {
                if (this._selectedYearActivity == value) return;
                this._selectedYearActivity = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedAgriculturalActivity;

        public SystemCodeDetail SelectedAgriculturalActivity
        {
            get => _selectedAgriculturalActivity;
            set
            {
                if (this._selectedAgriculturalActivity == value) return;
                this._selectedAgriculturalActivity = value;
                this.OnPropertyChanged();
            }
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedIsMotherResident
        {
            get => MotherResident;
            set => SetProperty(ref MotherResident, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsFatherResident
        {
            get => FatherResident;
            set => SetProperty(ref FatherResident, value);
        }

        private SystemCodeDetail _selectedMemberCanRead;

        public SystemCodeDetail SelectedMemberCanRead
        {
            get => _selectedMemberCanRead;
            set
            {
                if (this._selectedMemberCanRead == value) return;
                this._selectedMemberCanRead = value;
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberCanRead
        {
            get => MemberCanRead;
            set => SetProperty(ref MemberCanRead, value);
        }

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
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    IsPassportNoType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsNationalIdType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "Passport")
                {
                    IsPassportNoType = true;
                    IsNationalIdType = false;
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsPassportNoType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "DL")
                {
                    IsDrivingLicenseType = true;
                    IsNationalIdType = false;
                    IsPassportNoType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsDrivingLicenseType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "BirthCertificate")
                {
                    IsBirthCertificateType = true;
                    IsNationalIdType = false;
                    IsNationalIdCertificateType = false;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsBirthCertificateType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "NationalIDRegistrationCertificate")
                {
                    IsBirthCertificateType = false;
                    IsNationalIdType = false;
                    IsNationalIdCertificateType = true;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsNationalIdCertificateType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "NONE")
                {
                    IsNoneIdentityType = true;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    IsNationalIdType = false;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    AllowIdentityPhotoCapture = false;
                }

                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMemberFacialConsentNote;
        public SystemCodeDetail SelectedMemberFacialConsentNote
        {
            get => _selectedMemberFacialConsentNote;
            set
            {
                if (this._selectedMemberFacialConsentNote == value) return;
                this._selectedMemberFacialConsentNote = value;
                if (_selectedMemberFacialConsentNote != null && _selectedMemberFacialConsentNote.Code == "No")
                {
                    IsMemberNotConsented = _selectedMemberFacialConsentNote.Code == "No";
                    AllowPassportPhotoCapture = false;
                }
                else
                {
                    AllowPassportPhotoCapture = true;
                    IsMemberNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedMemberFingerprintConsentNote;
        public SystemCodeDetail SelectedMemberFingerprintConsentNote
        {
            get => _selectedMemberFingerprintConsentNote;
            set
            {
                if (this._selectedMemberFingerprintConsentNote == value) return;
                this._selectedMemberFingerprintConsentNote = value;
                if (_selectedMemberFingerprintConsentNote != null && _selectedMemberFingerprintConsentNote.Code == "No")
                {
                    IsMemberNotConsented = _selectedMemberFingerprintConsentNote.Code == "No";
                    IsConsentApplicantBiometric = false;
                }
                else
                {
                    IsConsentApplicantBiometric = true;
                    IsMemberNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }

        public bool _disableBiometricQuestions;
        public bool DisableBiometricQuestions
        {
            get => _disableBiometricQuestions;
            set { SetProperty(ref _disableBiometricQuestions, value); }
        }


        public bool _hasMissingBiometrics;
        public bool HasMissingBiometrics
        {
            get => _hasMissingBiometrics;
            set { SetProperty(ref _hasMissingBiometrics, value); }
        }


        public bool _isworkingReasonRequired;
        public bool IsWorkingReasonRequired
        {
            get => _isworkingReasonRequired;
            set { SetProperty(ref _isworkingReasonRequired, value); }
        }

        public bool _isBirthCertificateType;
        public bool IsBirthCertificateType
        {
            get => _isBirthCertificateType;
            set { SetProperty(ref _isBirthCertificateType, value); }
        }


        public bool _isNationalIdCertificateType;
        public bool IsNationalIdCertificateType
        {
            get => _isNationalIdCertificateType;
            set { SetProperty(ref _isNationalIdCertificateType, value); }
        }


        public bool _isDrivingLicenseType;
        public bool IsDrivingLicenseType
        {
            get => _isDrivingLicenseType;
            set { SetProperty(ref _isDrivingLicenseType, value); }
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


        private SystemCodeDetail _selectedGender;

        public SystemCodeDetail SelectedGender
        {
            get => _selectedGender;
            set
            {
                if (this._selectedGender == value) return;
                this._selectedGender = value;
                if (_selectedGender != null && _selectedGender.Code == "Female")
                {
                    IsFemale = _selectedGender.Code == "Female";

                    if (IsOver12 && IsFemale && Is49YearsAndBelow)
                    {
                        IsPreganantWoman = true;
                        IsLactatingWoman = true;
                    }
                    else
                    {
                        IsLactatingWoman = false;
                        IsPreganantWoman = false;
                    }
                }
                else
                {
                    IsFemale = false;
                    IsPreganantWoman = false;
                    IsLactatingWoman = false;
                }
                this.OnPropertyChanged();
            }

        }


        private RegistrationMember _selectedMother;

        public RegistrationMember SelectedMother
        {
            get => _selectedMother;
            set
            {
                if (this._selectedMother == value) return;
                this._selectedMother = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMonth;

        public SystemCodeDetail SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                if (this._selectedMonth == value) return;
                this._selectedMonth = value;
                if (_selectedMonth != null && _selectedMonth.Code != "0")
                {
                    var today = DateTime.Now.Date;

                    if (ActualAgeInYears > 0 && SelectedIsExactBirthDate.Code == "Yes")
                    {
                        var month = Convert.ToInt32(_selectedMonth.Code);
                        int year = today.Year;
                        if (month > today.Month)
                        {
                            year -= 1;
                        }

                        DateOfBirth = new DateTime(year - ActualAgeInYears, month, 15);
                    }

                    if (ActualAgeInYears < 1 && SelectedIsExactBirthDate.Code == "No")
                    {

                        int selectedMonth = Convert.ToInt32(SelectedMonth.Code); // Month (1-12)
                        var dateobirth = new DateTime(today.Year, selectedMonth, 15);
                        int year = today.Year;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (selectedMonth > today.Month)
                        {
                            year -= 1;
                        }

                        int day = 15;
                        // Ensure day is valid in the selected month (in case the day changes later)
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        var dateOfBirth = new DateTime(year, selectedMonth, day);
                        DateOfBirth = dateOfBirth;
                        MemberAgeInMonths = CalculateAgeInMonths(dateOfBirth);

                    }

                    if (ActualAgeInYears > 0 && SelectedIsExactBirthDate.Code == "No")
                    {
                        int month = Convert.ToInt32(_selectedMonth.Code);
                        int currentYear = today.Year - ActualAgeInYears;

                        // Default to the 15th day
                        int day = 15;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (month > today.Month)
                        {
                            currentYear -= 1;
                        }

                        // Ensure day is valid for that month and year
                        int daysInMonth = DateTime.DaysInMonth(currentYear, month);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        DateOfBirth = new DateTime(currentYear, month, day);

                    }

                    MemberDoesntKnowMonthOfBirth = false;
                }
                else
                {
                    MemberDoesntKnowMonthOfBirth = true;

                    //Age should be 15/July//CHECK IF  age is > 0
                    if (ActualAgeInYears > 0)
                    {
                        var today = DateTime.Now.Date;
                        int currentYear = today.Year - ActualAgeInYears;
                        int day = 15;
                        int month = 7;
                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (month > today.Month)
                        {
                            currentYear -= 1;
                        }

                        // Ensure day is valid for that month and year
                        int daysInMonth = DateTime.DaysInMonth(currentYear, 7);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        DateOfBirth = new DateTime(currentYear, month, day);
                    }
                    else
                    {
                        if (MemberAgeInMonths > 0)
                        {

                            int months = Convert.ToInt32(memberAgeInMonths);
                            var today = DateTime.Now.Date;
                            var correctDateOfBirth = today.AddMonths(-months);
                            int selectedMonth = correctDateOfBirth.Month;
                            int year = correctDateOfBirth.Year;
                            int day = 15;

                            // If the selected month is *after* today's month, the date would be in the future,
                            // so we subtract a year to make sure it's in the past.
                            if (selectedMonth > today.Month)
                            {
                                year -= 1;
                            }

                            int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth; // fallback to the last valid day of the month
                            }

                            DateOfBirth = new DateTime(year, selectedMonth, day);
                        }
                    }
                }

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
                if (_selectedRelationShip != null && _selectedRelationShip.Code.Trim() == "Other")
                {
                    HasOtherRelationship = true;
                }
                else
                {
                    HasOtherRelationship = false;
                }

                if (_selectedRelationShip != null && _selectedRelationShip.Code == "Self")
                {
                    IsHouseholdHead = true;
                    CanBeAlternateHouseholdHead = false;
                }
                else
                {
                    IsHouseholdHead = false;
                    CanBeAlternateHouseholdHead = true;
                }

                if (_selectedRelationShip != null && _selectedRelationShip.Code == "Guardian")
                {
                    IsHouseholdGuardian = true;
                    IsNotHouseholdGuardian = false;
                    IsOver12 = true;
                }
                else
                {
                    IsHouseholdGuardian = false;
                    IsNotHouseholdGuardian = true;
                }
                this.OnPropertyChanged();
            }

        }


        private SystemCodeDetail _selectedMaritalStatus;

        public SystemCodeDetail SelectedMaritalStatus
        {
            get => _selectedMaritalStatus;
            set
            {
                if (this._selectedMaritalStatus == value) return;
                this._selectedMaritalStatus = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedSectorName;

        public SystemCodeDetail SelectedSectorName
        {
            get => _selectedSectorName;
            set
            {
                if (this._selectedSectorName == value) return;
                this._selectedSectorName = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMemberRead;

        public SystemCodeDetail SelectedMemberRead
        {
            get => _selectedMemberRead;
            set
            {
                if (this._selectedMemberRead == value) return;
                this._selectedMemberRead = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMemberWrite;

        public SystemCodeDetail SelectedMemberWrite
        {
            get => _selectedMemberWrite;
            set
            {
                if (this._selectedMemberWrite == value) return;
                this._selectedMemberWrite = value;
                this.OnPropertyChanged();
            }
        }

        private string membersCount;

        public string MembersCount
        {
            get => membersCount;
            set => SetProperty(ref membersCount, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberCanWrite
        {
            get => MemberCanWrite;
            set => SetProperty(ref MemberCanWrite, value);
        }

        private SystemCodeDetail _selectedAttendingSchool;

        public SystemCodeDetail SelectedAttendingSchool
        {
            get => _selectedAttendingSchool;
            set
            {
                if (this._selectedAttendingSchool == value) return;
                this._selectedAttendingSchool = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedAttendedSchool;

        public SystemCodeDetail SelectedAttendedSchool
        {
            get => _selectedAttendedSchool;
            set
            {
                if (this._selectedAttendedSchool == value) return;
                this._selectedAttendedSchool = value;
                if (_selectedAttendedSchool != null && (_selectedAttendedSchool.Code == "YesNonQuranic" || _selectedAttendedSchool.Code == "YESBOTH"))
                {
                    IsHighestEducationalLevel = true;
                }
                else
                {
                    IsHighestEducationalLevel = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedCurrentSchoolLevel;

        public SystemCodeDetail SelectedCurrentSchoolLevel
        {
            get => _selectedCurrentSchoolLevel;
            set
            {
                if (this._selectedCurrentSchoolLevel == value) return;
                this._selectedCurrentSchoolLevel = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHighestAttendedSchoolLevel;

        public SystemCodeDetail SelectedHighestAttendedSchoolLevel
        {
            get => _selectedHighestAttendedSchoolLevel;
            set
            {
                if (this._selectedHighestAttendedSchoolLevel == value) return;
                this._selectedHighestAttendedSchoolLevel = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedMulnutritioned;

        public SystemCodeDetail SelectedMulnutritioned
        {
            get => _selectedMulnutritioned;
            set
            {
                if (this._selectedMulnutritioned == value) return;
                this._selectedMulnutritioned = value;
                if (_selectedMulnutritioned != null && _selectedMulnutritioned.Code == "Yes")
                {
                    HasSufferedMalnutrition = _selectedMulnutritioned.Code == "Yes";
                }
                else
                {
                    HasSufferedMalnutrition = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedhasReceivedVaccine;

        public SystemCodeDetail SelectedhasReceivedVaccine
        {
            get => _selectedhasReceivedVaccine;
            set
            {
                if (this._selectedhasReceivedVaccine == value) return;
                this._selectedhasReceivedVaccine = value;
                this.OnPropertyChanged();
            }
        }




        private SystemCodeDetail _selectedVaccine;

        public SystemCodeDetail SelectedVaccine
        {
            get => _selectedVaccine;
            set
            {
                if (this._selectedVaccine == value) return;
                this._selectedVaccine = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedJobSearching;

        public SystemCodeDetail SelectedJobSearching
        {
            get => _selectedJobSearching;
            set
            {
                if (this._selectedJobSearching == value) return;
                this._selectedJobSearching = value;
                if (_selectedJobSearching != null && _selectedJobSearching.Code == "Yes")
                {
                    IsLookingforJob = _selectedJobSearching.Code == "Yes";
                }
                else
                {
                    IsLookingforJob = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedAvaillableImmediately;

        public SystemCodeDetail SelectedAvaillableImmediately
        {
            get => _selectedAvaillableImmediately;
            set
            {
                if (this._selectedAvaillableImmediately == value) return;
                this._selectedAvaillableImmediately = value;
                this.OnPropertyChanged();
            }
        }

        private ObservableCollection<SystemCodeDetail> GetSelectedDisabilityTypes()
        {
            var selected = LoadedTypesOfDisability
                .Where(p => p.IsSelected == true)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        private SystemCodeDetail _selectedOwnActivities;

        public SystemCodeDetail SelectedOwnActivities
        {
            get => _selectedOwnActivities;
            set
            {
                if (this._selectedOwnActivities == value) return;
                this._selectedOwnActivities = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedHasDisability;

        public SystemCodeDetail SelectedHasDisability
        {
            get => _selectedHasDisability;
            set
            {
                if (this._selectedHasDisability == value) return;
                this._selectedHasDisability = value;
                if (_selectedHasDisability != null && _selectedHasDisability.Code == "Yes")
                {
                    HasDisbality = true;
                }
                else
                {
                    HasDisbality = false;
                }

                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedIsExactBirthDate;

        public SystemCodeDetail SelectedIsExactBirthDate
        {
            get => _selectedIsExactBirthDate;
            set
            {
                if (this._selectedIsExactBirthDate == value) return;
                this._selectedIsExactBirthDate = value;
                if (_selectedIsExactBirthDate != null && _selectedIsExactBirthDate.Code == "No")
                {
                    IsNotExactDateOfBirth = true;
                    IsExactDateOfBirth = false;

                    if (Member.AgeInYears < 1)
                    {
                        IsAgeBelowOne = true;
                    }
                    else
                    {
                        IsAgeBelowOne = false;
                    }

                }
                else
                {
                    IsNotExactDateOfBirth = false;
                    IsExactDateOfBirth = true;

                }
                this.OnPropertyChanged();
            }
        }



        private SystemCodeDetail _selectedHasHealthInsurance;

        public SystemCodeDetail SelectedHasHealthInsurance
        {
            get => _selectedHasHealthInsurance;
            set
            {
                if (this._selectedHasHealthInsurance == value) return;
                this._selectedHasHealthInsurance = value;
                this.OnPropertyChanged();
            }
        }

        private bool _otherTypeOfSector;

        public bool OtherTypeOfSector
        {
            get => _otherTypeOfSector;
            set => SetProperty(ref _otherTypeOfSector, value);
        }

        private RegistrationMember selectedMember;

        public RegistrationMember SelectedMember
        {
            get { return selectedMember; }
            set
            {
                selectedMember = value;
                OnPropertyChanged();
                if (selectedMember == null)
                {
                    return;
                }
                OnSelectedRegMember(value);
                return;
                selectedMember = null;
            }
        }

        private async void OnSelectedRegMember(RegistrationMember item)
        {
            try
            {
                if (item == null)
                    return;
                //await Shell.Current.GoToAsync($"{nameof(HouseholdMembersRegistrationPage)}?{nameof(HouseholdMembersRegistrationPage.RegistrationId)}={item.HouseholdId}&{nameof(HouseholdMembersRegistrationPage.MemberId)}={item.Id}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.Error,
                message: e.Message,
                AppResources.OK);
            }
        }


        private SystemCodeDetail _selectedHasChronicillness;

        public SystemCodeDetail SelectedHasChronicillness
        {
            get => _selectedHasChronicillness;
            set
            {
                if (this._selectedHasChronicillness == value) return;
                this._selectedHasChronicillness = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedWorkedinMonth;
        public SystemCodeDetail SelectedWorkedInMonth
        {
            get => _selectedWorkedinMonth;
            set
            {
                if (this._selectedWorkedinMonth == value) return;
                this._selectedWorkedinMonth = value;
                if (_selectedWorkedinMonth != null)
                {
                    if (_selectedWorkedinMonth.Code == "Yes")
                    {
                        HasWorked30Days = _selectedWorkedinMonth.Code == "Yes";
                        NotWorked7Days = false;
                    }
                    else
                    {
                        HasWorked30Days = false;
                        NotWorked7Days = true;
                    }
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHasJobAbsentReturnTo;
        public SystemCodeDetail SelectedHasJobAbsentReturnTo
        {
            get => _selectedHasJobAbsentReturnTo;
            set
            {
                if (this._selectedHasJobAbsentReturnTo == value) return;
                this._selectedHasJobAbsentReturnTo = value;
                if (_selectedHasJobAbsentReturnTo != null)
                {
                    if (_selectedHasJobAbsentReturnTo.Code == "Yes")
                    {
                        HasJobAbsentLast7Days = true;
                        HasNoJobAbsentLast7Days = false;
                        HasWorked30Days = true;
                    }
                    else
                    {
                        HasJobAbsentLast7Days = false;
                        HasNoJobAbsentLast7Days = true;
                        HasWorked30Days = false;
                    }
                }
                this.OnPropertyChanged();
            }
        }

        public bool IsExactAge
        {
            get => isExactAge;
            set { SetProperty(ref isExactAge, value); }
        }


        private SystemCodeDetail _selectedPhoneOwnership;
        public SystemCodeDetail SelectedPhoneOwnership
        {
            get => _selectedPhoneOwnership;
            set
            {
                if (this._selectedPhoneOwnership == value) return;
                this._selectedPhoneOwnership = value;
                if (_selectedPhoneOwnership != null && _selectedPhoneOwnership.Code != "OutsidePersonOwned")
                {
                    IsOwnershipApplicantOrMember = true;
                }
                else
                {
                    IsOwnershipApplicantOrMember = false;
                }
                this.OnPropertyChanged();
            }

        }
        public bool isOwnershipApplicantOrMember;
        public bool IsOwnershipApplicantOrMember
        {
            get => isOwnershipApplicantOrMember;
            set { SetProperty(ref isOwnershipApplicantOrMember, value); }
        }

        private SystemCodeDetail _selectedOtherPhoneOwnership;
        public SystemCodeDetail SelectedOtherPhoneOwnership
        {
            get => _selectedOtherPhoneOwnership;
            set
            {
                if (this._selectedOtherPhoneOwnership == value) return;
                this._selectedOtherPhoneOwnership = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedAlternativePhoneOption;
        public SystemCodeDetail SelectedAlternativePhoneOption
        {
            get => _selectedAlternativePhoneOption;
            set
            {
                if (this._selectedAlternativePhoneOption == value) return;
                this._selectedAlternativePhoneOption = value;

                if (_selectedAlternativePhoneOption != null && _selectedAlternativePhoneOption.Code == "Yes")
                {
                    HasAlternatePhone = true;
                }
                else
                {

                    HasAlternatePhone = false;
                }
                this.OnPropertyChanged();
            }
        }

        public bool hasAlternatePhone;
        public bool HasAlternatePhone
        {
            get => hasAlternatePhone;
            set { SetProperty(ref hasAlternatePhone, value); }
        }

        private ObservableCollection<SelectableItemWrapper<SystemCodeDetail>> GetSelectedMisssingFingerPrintReasons()
        {
            var selected = LoadedMissingFingerReasons.Where(x => x.IsSelected == true).ToList();
            return new ObservableCollection<SelectableItemWrapper<SystemCodeDetail>>(selected);
        }


        public HouseholdMemberFingerPrint MemberFingerPrint;

        private readonly RegistrationMemberValidator _validator;


        [RelayCommand]
        private async Task SaveHouseHoldMember()
        {

            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                var reg = this.Member;

                var household = this.Registration;

                var errorMessage = "";

                if (SelectedRelationship != null && SelectedRelationship.Code == "Guardian")
                {
                    household.ActivateHouseholdFingerprints = true;

                    if (SelectedPhoneOwnership != null)
                    {
                        household.PhoneOwnershipId = SelectedPhoneOwnership.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.PhoneNumberOwnershipRespondent + "\n";
                    }

                    if (SelectedOtherPhoneOwnership != null)
                    {
                        household.AlternatePhoneOwnershipId = SelectedOtherPhoneOwnership.Id;
                    }


                    if (SelectedAlternativePhoneOption != null)
                    {
                        household.HasAlternatePhoneId = SelectedAlternativePhoneOption.Id;
                        if (SelectedAlternativePhoneOption.Code == "No")
                        {
                            household.AlternativePhoneNumber = string.Empty;
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(household.AlternativePhoneNumber))
                            {
                                if (household.PhoneNumber == household.AlternativePhoneNumber)
                                {
                                    errorMessage += AppResources.MainPhoneNumberSameAsAlternate + "\n";
                                }
                            }
                            else
                            {
                                errorMessage += AppResources.AlternatePhoneNumberRespondent + "\n";
                            }
                        }
                    }
                    else
                    {
                        errorMessage += AppResources.AlternatePhoneNumber + " \n ";
                    }

                    if (SelectedRespondentFirstNameShowPopup != null && SelectedRespondentFirstNameShowPopup.Name != "None")
                    {
                        household.FirstName = SelectedRespondentFirstNameShowPopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.RespondentFirstName + "\n";
                    }

                    if (SelectedRespondentMiddleNamePopup != null && SelectedRespondentMiddleNamePopup.Name != "None")
                    {
                        household.MiddleName = SelectedRespondentMiddleNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.RespondentMiddleName + "\n";
                    }

                    if (SelectedRespondentLastNamePopup != null && SelectedRespondentLastNamePopup.Name != "None")
                    {

                        household.LastName = SelectedRespondentLastNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.RespondentLastName + "\n";
                    }


                    if (SelectedRespondentFourthNamePopup != null && SelectedRespondentFourthNamePopup.Name != "None")
                    {
                        household.OtherNames = SelectedRespondentFourthNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.RespondentsOtherNames + "\n";
                    }

                    if (!string.IsNullOrEmpty(household.PhoneNumber))
                    {

                        var mainNorm = NormalizePhone(household.PhoneNumber);
                        if (string.IsNullOrWhiteSpace(mainNorm))
                        {
                            errorMessage += AppResources.HouseholdTelephoneNumber + "\n";
                        }
                        else if (mainNorm.Length != 9 || !mainNorm.All(char.IsDigit))
                        {
                            errorMessage += AppResources.MobilePhoneNumberLength + "\n";
                        }

                        household.PhoneNumber = ToFullPhone(household.PhoneNumber);
                    }

                    if (!string.IsNullOrEmpty(household.AlternativePhoneNumber))
                    {
                        var altNorm = NormalizePhone(household.AlternativePhoneNumber);
                        if (!string.IsNullOrWhiteSpace(altNorm))
                        {
                            if (altNorm.Length != 9 || !altNorm.All(char.IsDigit))
                            {
                                errorMessage += AppResources.AlternatePhoneNumberLength + "\n";
                            }
                            else
                            {
                                var mainNorm = NormalizePhone(household.PhoneNumber);
                                if (mainNorm != null && mainNorm == altNorm)
                                    errorMessage += AppResources.MainPhoneNumberSameAsAlternate + "\n";
                            }
                        }

                        household.AlternativePhoneNumber = ToFullPhone(household.AlternativePhoneNumber);
                    }


                    if (SelectedIdenityType != null)
                    {
                        household.IdentityTypeId = SelectedIdenityType.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.IdentityType + "\n ";
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "National ID")
                    {
                        if (string.IsNullOrEmpty(household.IdentityNumber) && household.IdentityNumber.Length < 14)
                        {
                            errorMessage += AppResources.IdenitityNumber + "\n " + AppResources.ApplicantIdentityNumber;
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "NationalIDRegistrationCertificate")
                    {
                        if (string.IsNullOrEmpty(household.IdentityNumber) && household.IdentityNumber.Length < 11)
                        {
                            errorMessage += AppResources.IdenitityNumber;
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "Passport")
                    {
                        household.IdentityNumber = household.PassportNo;
                        if (!string.IsNullOrEmpty(household.PassportNo) && household.PassportNo.Length < 8)
                        {
                            errorMessage += AppResources.PassportNumber + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "DL")
                    {
                        household.IdentityNumber = household.DriverLicenceNo;

                        if (!string.IsNullOrEmpty(household.DriverLicenceNo) && household.DriverLicenceNo.Length < 3)
                        {
                            errorMessage += AppResources.DriversLicense + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "BirthCertificate")
                    {
                        household.IdentityNumber = household.BirthCertificateNo;

                        if (!string.IsNullOrEmpty(household.BirthCertificateNo) && household.BirthCertificateNo.Length < 3)
                        {
                            errorMessage += AppResources.BirthCertificateNumber + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "National ID"
                        && !string.IsNullOrEmpty(household.IdentityNumber) && household.IdentityNumber.Length < 14)
                    {
                        errorMessage += AppResources.NationalIdNumberLength + "\n ";
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "PassportNo")
                    {
                        if (!string.IsNullOrEmpty(household.PassportNo) && household.PassportNo.Length < 3)
                        {
                            errorMessage += AppResources.PassportDigitsLength + "\n ";
                        }
                        if (!string.IsNullOrEmpty(household.PassportNo) && !char.IsLetter(household.PassportNo[0]))
                        {
                            errorMessage += AppResources.PassportNumberAlphabet + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "DL")
                    {
                        if (string.IsNullOrEmpty(household.DriverLicenceNo))
                        {
                            errorMessage += AppResources.DriversLicense + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "BirthCertificate")
                    {
                        if (string.IsNullOrEmpty(household.BirthCertificateNo))
                        {
                            errorMessage += AppResources.BirthCertificateNumber + "\n ";
                        }
                    }

                    if (SelectedMemberFingerprintConsentNote != null)
                    {
                        household.RespondentFingerPrintConsentId = SelectedMemberFingerprintConsentNote.Id;

                        if (SelectedMemberFingerprintConsentNote.Code == "No")
                        {
                            if (SelectedMemberConsentReasons != null)
                            {
                                household.RespondentConsentReasonId = SelectedMemberConsentReasons.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.MemberConsentReasons + "\n ";
                            }

                            if (MemberFingerPrints != null && MemberFingerPrints.Count > 0)
                            {
                                errorMessage += "The Member has refused fingerprinting but fingerprints have been captured. Please remove the fingerprints or change the consent note. \n";
                            }
                        }
                    }
                    else
                    {
                        errorMessage += AppResources.HouseholdMemberConsentNoteFingerPrint + "\n ";
                    }

                    var reasons = GetSelectedMisssingFingerPrintReasons();
                    if (SelectedMemberFingerprintConsentNote != null && SelectedMemberFingerprintConsentNote.Code == "Yes" && reasons != null &&
                        reasons.Count < 1 && MemberFingerPrints.Count < 10)
                    {
                        errorMessage += AppResources.FingerPrintReasons + "\n ";
                    }

                    if (SelectedMemberFacialConsentNote != null)
                    {
                        household.RespondentFacialConsentId = SelectedMemberFacialConsentNote.Id;

                        if (SelectedMemberConsentReasons != null)
                        {
                            household.RespondentConsentReasonId = SelectedMemberConsentReasons.Id;
                        }
                    }
                    else
                    {
                        errorMessage += AppResources.HouseholdMemberConsentNoteFacial + "\n ";
                    }


                    if (!string.IsNullOrEmpty(household.IdentityNumber) && string.IsNullOrEmpty(identificationImagePath))
                    {
                        errorMessage += AppResources.TakeIdentityPhoto + "\n ";
                    }

                    var boolNooption = App.Database.SystemCodeDetailGetByCode("BA", "No");
                    household.IsApplicantHeadId = boolNooption.Id;

                    if (household != null && errorMessage == "")
                    {

                        var guardian = await App.Database.SystemCodeDetailGetByCodeAsync("Guardian");
                        var node = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "RelationshipId", guardian.Id.ToString()).FirstOrDefault();
                        if (node != null)
                        {
                            node.IsComplete = true;
                            await App.Database.UpdateAsync(node);
                        }

                        //clear all the member fingerprints
                        var fingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                        if (fingerprints.Any())
                            foreach (var item in fingerprints)
                                await App.Database.DeleteAsync(item);

                        if (MemberFingerPrints != null && MemberFingerPrints.Count() > 0)
                        {
                            foreach (var item in MemberFingerPrints)
                            {
                                item.RespondentHouseholdId = household.Id;
                                await App.Database.CreateAsync(item);
                            }
                        }

                        //missing fingerreasons
                        var allreasons = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null);
                        if (allreasons.Any())
                            foreach (var item in allreasons)
                                App.Database.Delete(item);


                        var missingmemberfingerreasons = GetSelectedMisssingFingerPrintReasons();
                        if (missingmemberfingerreasons != null && missingmemberfingerreasons.Any())
                        {
                            foreach (var reason in missingmemberfingerreasons)
                            {
                                HouseholdMemberMissingFingerPrint selectedreason = new();
                                selectedreason.ReasonId = reason.Item.Id;
                                selectedreason.RespondentHouseholdId = household.Id;
                                await App.Database.CreateAsync(selectedreason);
                            }
                        }


                        await App.Database.UpdateAsync<Registration>(household);

                        //Update household
                        var toast = Toast.Make(AppResources.HouseholdMemberAdedd, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                        await toast.Show();

                        bool answer = await Application.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.FinishedAddingMembers, AppResources.ProceedDisplacement, AppResources.AddMoreMembers);
                        if (answer)
                        {
                            await MopupService.Instance.PopAsync();
                            await Shell.Current.GoToAsync($"./{nameof(HouseholdRegistrationDisplacementPage)}?{nameof(HouseholdRegistrationDisplacementPage.RegistrationId)}={Registration.Id}");
                            return;
                        }
                        else
                        {

                            await MopupService.Instance.PopAsync();
                            FamilyTreeEvents.RequestRefresh(Registration.Id);
                            await Shell.Current.GoToAsync($"../{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Registration.Id}");

                            return;
                        }
                    }
                    else
                    {
                        if (errorMessage.Length > 0)
                        {
                            ValidateMessage = $"{errorMessage}";
                            await App.Current.MainPage.DisplayAlert(
                             title: AppResources.CheckDataTry,
                             message: ValidateMessage,
                             AppResources.OK);
                            IsBusy = false;
                        }
                        return;
                    }

                }
                else
                {

                    var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
                    var residencebooleanyes = App.Database.SystemCodeDetailGetByCode("PR", "Yes");
                    var memberstatus = App.Database.SystemCodeDetailGetByCode("MemberStatus", "Active");

                    reg.DateOfBirth = DateOfBirth;
                    reg.StatusId = memberstatus.Id;

                    if (SelectedMasterFirstNamePopup != null && SelectedMasterFirstNamePopup.Name != "None")
                    {
                        reg.FirstName = SelectedMasterFirstNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.FirstName + "\n";
                    }

                    if (SelectedMasterMiddleNamePopup != null && SelectedMasterMiddleNamePopup.Name != "None")
                    {
                        reg.MiddleName = SelectedMasterMiddleNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.MiddleName + "\n";
                    }

                    if (SelectedMasterLastNamePopup != null && SelectedMasterLastNamePopup.Name != "None")
                    {

                        reg.LastName = SelectedMasterLastNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.LastName + "\n";
                    }


                    if (SelectedMasterFourthNamePopup != null && SelectedMasterFourthNamePopup.Name != "None")
                    {
                        reg.OtherNames = SelectedMasterFourthNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += AppResources.OtherNames + "\n";
                    }


                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "Passport")
                    {
                        reg.IdentityNumber = reg.PassportNo;
                        if (!string.IsNullOrEmpty(reg.PassportNo) && reg.PassportNo.Length < 9)
                        {
                            errorMessage += AppResources.PassportNumber + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "DL")
                    {
                        reg.IdentityNumber = reg.DriverLicenceNo;
                        if (!string.IsNullOrEmpty(reg.DriverLicenceNo) && reg.DriverLicenceNo.Length < 3)
                        {
                            errorMessage += AppResources.DriversLicense + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "BirthCertificate")
                    {
                        reg.IdentityNumber = reg.BirthCertificateNo;

                        if (!string.IsNullOrEmpty(reg.BirthCertificateNo) && reg.BirthCertificateNo.Length < 3)
                        {
                            errorMessage += AppResources.BirthCertificateNumber + "\n ";
                        }
                    }



                    if (!IsEdit)
                    {
                        int totalmembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Registration.Id.ToString()).ToList().Count();
                        reg.SerialNumber = Convert.ToString(totalmembers + 1);
                    }



                    if (SelectedIdenityType != null)
                    {
                        reg.IdentityTypeId = SelectedIdenityType.Id;
                    }

                    if (SelectedGender != null)
                    {
                        reg.SexId = SelectedGender.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.MemberGender + "\n";
                    }

                    if (SelectedRelationship != null)
                    {
                        reg.RelationshipId = SelectedRelationship.Id;

                        if (SelectedRelationship.Code == "Other")
                        {
                            if (string.IsNullOrEmpty(reg.RelationshipOther))
                            {
                                errorMessage += AppResources.MemberOtherRelationship + "\n";
                            }
                        }
                        if (SelectedRelationship.Code == "Spouse")
                        {
                            if (SelectedMaritalStatus != null)
                            {
                                reg.MaritalStatusId = SelectedMaritalStatus.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.MaritalStatus + "\n";
                            }
                        }
                    }


                    if (SelectedGender != null)
                    {
                        reg.SexId = SelectedGender.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.MemberGender + "\n";
                    }

                    if (SelectedApplicantNominatedHHHead != null)
                    {
                        reg.NominatedAsAlternateHHHeadId = SelectedApplicantNominatedHHHead.Id;
                    }

                    if (SelectedApplicantConsentNote != null)
                    {
                        reg.MemberFingerprintConsentId = SelectedApplicantConsentNote.Id;

                        if (SelectedApplicantConsentNote != null && SelectedApplicantConsentNote.Code == "Others")
                        {
                            if (string.IsNullOrEmpty(reg.MemberConsentOther))
                            {
                                errorMessage += AppResources.MemberConsentReasonsOther + "\n";
                            }
                        }
                    }

                    if (SelectedIsExactBirthDate != null)
                    {
                        reg.KnowsDOBId = SelectedIsExactBirthDate.Id;

                        if (SelectedIsExactBirthDate.Code == "No")
                        {
                            if (SelectedMonth != null)
                            {
                                reg.MonthOfBirthId = SelectedMonth.Id;

                                if (SelectedMonth.Code != "0" && ActualAgeInYears > 0)
                                {
                                    MemberAgeInMonths = 0;
                                    reg.MonthOfBirthId = SelectedMonth.Id;
                                    reg.ActualAgeInYears = ActualAgeInYears;
                                    reg.AgeInYears = ActualAgeInYears;
                                    reg.DateOfBirth = DateOfBirth;
                                }
                                if (SelectedMonth != null && SelectedMonth.Code != "0" && MemberAgeInMonths > 0)
                                {
                                    reg.MonthOfBirthId = SelectedMonth.Id;
                                    reg.AgeInMonths = MemberAgeInMonths;
                                    reg.AgeInYears = ActualAgeInYears;
                                    reg.DateOfBirth = DateOfBirth;
                                }
                            }
                            if (SelectedMonth == null && ActualAgeInYears > 0)
                            {
                                reg.MonthOfBirthId = LoadedMonths.Where(x => x.Code == "7").FirstOrDefault().Id;
                                reg.DateOfBirth = DateOfBirth;
                            }
                        }
                        else
                        {
                            if (DateOfBirth != null)
                            {
                                reg.DateOfBirth = DateOfBirth;

                                var currentDate = DateTime.Now.Date;  // Only consider the date, ignore time

                                var birthDate = DateOfBirth?.Date ?? currentDate;     // Only consider the date, ignore time

                                int yearsDifference = currentDate.Year - birthDate.Year;

                                int monthsDifference = currentDate.Month - birthDate.Month;

                                if (monthsDifference < 0)
                                {
                                    yearsDifference--;
                                    monthsDifference += 12;
                                }

                                // Combine years and months
                                int ageInMonths = yearsDifference * 12 + monthsDifference;
                                int memberage = DateOfBirth.HasValue ? CalculateAge(DateOfBirth.Value) : 0;
                                reg.AgeInYears = memberage;
                                reg.ActualAgeInYears = memberage;
                                reg.AgeInMonths = ageInMonths;
                            }
                            else
                            {
                                errorMessage += AppResources.DateofBirth + "\n";
                            }
                        }
                    }
                    else
                    {
                        errorMessage += AppResources.ExactDateofBirth + "\n";
                    }


                    if (SelectedIsMotherResident != null)
                    {

                        reg.IsMotherResidentId = SelectedIsMotherResident.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.IsMotherResident + "\n";
                    }


                    if (SelectedGender != null && SelectedGender.Code == "Female")
                    {
                        if (reg.AgeInYears >= 12 && reg.AgeInYears <= 49)
                        {
                            if (SelectedPregnantLactating != null)
                            {
                                reg.IsPregnantId = SelectedPregnantLactating.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.IsPregnantMother + "\n";
                            }
                        }
                        else
                        {
                            reg.IsPregnantId = null;
                        }
                    }
                    else
                    {
                        reg.IsPregnantId = null;
                    }

                    if (SelectedIsFatherResident != null)
                    {
                        reg.IsFatherResidentId = SelectedIsFatherResident.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.IsFatherResident + "\n";
                    }

                    if (IsOver12)
                    {
                        if (SelectedMaritalStatus != null)
                        {
                            reg.MaritalStatusId = SelectedMaritalStatus.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.MaritalStatus + "\n";
                        }
                    }
                    else
                    {
                        reg.MaritalStatusId =null;
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code != "Other" && SelectedIdenityType.Code != "NONE")
                    {
                        if (string.IsNullOrEmpty(reg.IdentityNumber))
                        {

                            errorMessage += AppResources.MemberIdentityNumber + "\n";
                        }
                    }

                    if (IsHouseholdHead && SelectedIsMotherResident != null && SelectedIsMotherResident.Code != "Yes")
                    {
                        if (string.IsNullOrEmpty(reg.MotherFirstName) || reg.MotherFirstName == "None" || SelectedMotherFirstNamePopup.Name == "None")
                        {
                            errorMessage += AppResources.MotherFirstName + "\n";
                        }
                        else
                        {
                            reg.MotherFirstName = SelectedMotherFirstNamePopup.Name;
                        }

                        if (string.IsNullOrEmpty(reg.MotherMiddleName) || reg.MotherMiddleName == "None" || SelectedMotherMiddleNamePopup.Name == "None")
                        {
                            errorMessage += AppResources.MotherMiddleName + "\n";
                        }
                        else
                        {
                            reg.MotherMiddleName = SelectedMotherMiddleNamePopup.Name;
                        }

                        if (string.IsNullOrEmpty(reg.MotherOtherNames) || reg.MotherOtherNames == "None" || SelectedMotherFourthNamePopup.Name == "None")
                        {
                            errorMessage += AppResources.MotherFourthName + "\n";
                        }
                        else
                        {
                            reg.MotherOtherNames = SelectedMotherFourthNamePopup.Name;
                        }
                        if (string.IsNullOrEmpty(reg.MotherLastName) || reg.MotherLastName == "None" || SelectedMotherLastNamePopup.Name == "None")
                        {
                            errorMessage += AppResources.MotherLastName + "\n";
                        }
                        else
                        {
                            reg.MotherLastName = SelectedMotherLastNamePopup.Name;
                        }
                    }

                    if (SelectedIdenityType != null)
                    {
                        reg.IdentityTypeId = SelectedIdenityType.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.MemberTypeofIdenitification + "\n";
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "National ID" && !string.IsNullOrEmpty(reg.IdentityNumber) && (reg.IdentityNumber.Length < 11 || reg.IdentityNumber.Length < 14))
                    {
                        errorMessage += AppResources.NationalIdNumberLength + "\n";
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "PassportNo")
                    {
                        if (reg.IdentityNumber.Length < 9)
                        {
                            errorMessage += AppResources.PassportDigitsLength + "\n";
                        }
                        if (!char.IsLetter(reg.IdentityNumber[0]))
                        {
                            errorMessage += AppResources.PassportNumberAlphabet + "\n";
                        }
                    }


                    var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Father or mother");

                    int CheckNumberofParents = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "RelationshipId", relationship.Id.ToString()).ToList().Where(c => c.HouseholdId == Registration.Id).Count();

                    if (CheckNumberofParents > 2)
                    {
                        errorMessage += AppResources.Parentsvalidations + "\n";
                    }

                    if (IsExactDateOfBirth)
                    {
                        reg.ActualAgeInYears = DateOfBirth.HasValue ? CalculateAge(DateOfBirth.Value) : 0;

                    }

                    if (Member.AgeInYears < 15 && SelectedIdenityType != null && SelectedIdenityType.Code == "National ID")
                    {
                        errorMessage += AppResources.HouseholdHeadAgeLimit + "\n";
                    }

                    //////////////////////EDUCATION INFORMATION

                    if (IsOver5)
                    {
                        if (SelectedMemberWrite != null)
                        {
                            reg.MemberCanWriteId = SelectedMemberWrite.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.MemberCanWrite + "\n";
                        }

                        if (SelectedMemberCanRead != null)
                        {
                            reg.MemberCanReadId = SelectedMemberCanRead.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.MemberCanRead + "\n";
                        }

                        if (SelectedIsAttendingSchool != null)
                        {
                            reg.IsAttendingSchoolId = SelectedIsAttendingSchool.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.HasAttendingSchool + "\n";
                        }


                        if (SelectedIsAttendingSchool != null && SelectedIsAttendingSchool.Code == "YESBOTH" || SelectedIsAttendingSchool.Code == "YesNonQuranic")
                        {
                            if (SelectedCurrentSchoolLevel != null)
                            {
                                reg.CurrentSchoolLevelId = SelectedCurrentSchoolLevel.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.CurrentSchoolLevel + "\n";
                            }
                        }
                        else
                        {
                            if (SelectedAttendedSchool != null)
                            {
                                reg.HasAttendedSchoolId = SelectedAttendedSchool.Id;

                                if (SelectedHighestAttendedSchoolLevel != null)
                                {
                                    reg.HighestSchoolLevelId = SelectedHighestAttendedSchoolLevel.Id;
                                }

                                if (SelectedAttendedSchool.Code == "YESBOTH" || SelectedAttendedSchool.Code == "YesNonQuranic")
                                {
                                    if (SelectedHighestAttendedSchoolLevel != null)
                                    {
                                        reg.HighestSchoolLevelId = SelectedHighestAttendedSchoolLevel.Id;
                                    }
                                    else
                                    {
                                        errorMessage += AppResources.HighSchoolLevelId + "\n";
                                    }
                                }
                            }
                            else
                            {
                                reg.HasAttendedSchoolId = null;
                            }
                        }
                    }
                    else
                    {
                        reg.MemberCanWriteId =null;
                        reg.HighestSchoolLevelId = null;
                        reg.HasAttendedSchoolId = null;
                        reg.CurrentSchoolLevelId = null;
                        reg.MemberCanReadId = null;
                    }

                    //////////////////HEALTH/ DISABILITY DETAILS

                    if (IsNotOver5)
                    {
                        if (SelectedhasReceivedVaccine != null)
                        {
                            reg.HasReceivedVaccineId = SelectedhasReceivedVaccine.Id;
                        }
                    }

                    if (IsOver5)
                    {
                        if (SelectedhasReceivedVaccine != null)
                        {
                            reg.HasReceivedVaccineId = SelectedhasReceivedVaccine.Id;
                        }
                    }

                    if (IsNotOver5)
                    {
                        if (SelectedhasReceivedVaccine != null)
                        {
                            reg.HasReceivedVaccineId = SelectedhasReceivedVaccine.Id;
                        }
                    }

                    if (SelectedHasChronicillness != null)
                    {
                        reg.HasChronicIllnessId = SelectedHasChronicillness.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.HasChronicillness + "\n";
                    }

                    if (SelectedHasHealthInsurance != null)
                    {
                        reg.HasHealthInsuranceId = SelectedHasHealthInsurance.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.HasHealthInsurance + "\n";
                    }

                    if (Is10AndOver)
                    {
                        if (reg.IsPregnantId == boleanoptionyes.Id)
                        {
                            if (SelectedReceivedPrenatalCare != null)
                            {
                                reg.HasReceivedPreNatalCareId = SelectedReceivedPrenatalCare.Id;
                            }
                        }
                    }


                    //////////////////////Employement Details
                    if (Is10AndOver)
                    {
                        if (SelectedWorkedInMonth != null)
                        {
                            reg.HasWorkedInMonthId = SelectedWorkedInMonth.Id;

                            if (SelectedWorkedInMonth.Code == "No")
                            {
                                if (SelectedHasJobAbsentReturnTo != null)
                                {
                                    reg.HasJobAbsentReturnToId = SelectedHasJobAbsentReturnTo.Id;
                                }
                                else
                                {
                                    errorMessage += AppResources.HasWorkedForPay + "\n";
                                }
                            }
                        }
                        else
                        {
                            errorMessage += AppResources.HasWorkedInMonth + "\n";
                        }

                        if (reg.HasWorkedInMonthId == boleanoptionyes.Id)
                        {
                            if (SelectedMonthActivity != null)
                            {
                                reg.MonthMainActivityId = SelectedMonthActivity.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.MonthMainActivity + "\n";
                            }


                            if (SelectedSector != null)
                            {
                                reg.SectorId = SelectedSector.Id;

                                if (SelectedSector.Code == "Agriculture")
                                {
                                    if (SelectedAgriculturalActivity != null)
                                    {
                                        reg.AgriculturalActivityTypeId = SelectedAgriculturalActivity.Id;
                                    }
                                    else
                                    {
                                        errorMessage += AppResources.Agricultureactivity + "\n";
                                    }
                                }
                            }
                            else
                            {
                                errorMessage += AppResources.SectorId + "\n";
                            }
                        }
                        else
                        {
                            if (SelectedWorkedInMonth != null && SelectedWorkedInMonth.Code == "No" && SelectedHasJobAbsentReturnTo != null && SelectedHasJobAbsentReturnTo.Code == "No")
                            {
                                if (SelectedJobSearching != null)
                                {
                                    reg.IsJobSearchingId = SelectedJobSearching.Id;

                                    if (SelectedJobSearching.Code == "Yes")
                                    {
                                        if (SelectedAvaillableImmediately != null)
                                        {
                                            reg.AvaillableToWorkImmidiatelyId = SelectedAvaillableImmediately.Id;
                                        }
                                        else
                                        {
                                            errorMessage += AppResources.AvaillableInTwoWeeks + "\n";
                                        }
                                    }
                                }
                                else
                                {
                                    errorMessage += AppResources.IsJobSearching + "\n";
                                }
                            }
                            else
                            {
                                reg.IsJobSearchingId = null;
                                reg.AvaillableToWorkImmidiatelyId = null;
                            }
                        }
                        if (reg.HasWorkedInYearId == boleanoptionyes.Id)
                        {
                            if (reg.MonthsWorked > 12 || reg.MonthsWorked < 1)
                            {
                                errorMessage += AppResources.MonthsRequired + "\n";
                            }
                        }
                    }

                    if (SelectedOwnActivities != null)
                    {
                        reg.WorkedInOwnHouseholdFarmingId = SelectedOwnActivities.Id;
                    }


                    //Duplicate Parents
                    var parentsrelationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Father or mother");
                    int checkNumberofParents = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "RelationshipId", parentsrelationship.Id.ToString()).ToList().Where(c => c.HouseholdId == Registration.Id).Count();

                    if (checkNumberofParents > 2)
                    {
                        errorMessage += AppResources.Parentsvalidations + "\n";
                    }


                    //Update the Members
                    if (IsOver12)
                    {
                        if (SelectedMemberFingerprintConsentNote != null)
                        {
                            reg.MemberFingerprintConsentId = SelectedMemberFingerprintConsentNote.Id;

                            if (SelectedMemberFingerprintConsentNote.Code == "No")
                            {
                                if (SelectedMemberConsentReasons != null)
                                {
                                    reg.MemberConsentReasonId = SelectedMemberConsentReasons.Id;
                                }

                                if (MemberFingerPrints != null && MemberFingerPrints.Count > 0)
                                {
                                    errorMessage += "The Member has refused fingerprinting but fingerprints have been captured. Please remove the fingerprints or change the consent note. \n";
                                }
                            }
                        }
                        else
                        {
                            errorMessage += AppResources.HouseholdMemberConsentNoteFingerPrint + "\n";
                        }

                        var reasons = GetSelectedMisssingFingerPrintReasons();
                        if (SelectedMemberFingerprintConsentNote != null && SelectedMemberFingerprintConsentNote.Code == "Yes" && reasons != null &&
                            reasons.Count < 1 && MemberFingerPrints != null && MemberFingerPrints.Count < 10)
                        {
                            errorMessage += AppResources.FingerPrintReasons + "\n";
                        }

                        if (SelectedMemberFacialConsentNote != null)
                        {
                            reg.MemberFacialConsentId = SelectedMemberFacialConsentNote.Id;

                            if (SelectedMemberFacialConsentNote.Code == "No")
                            {
                                if (SelectedMemberConsentReasons != null)
                                {
                                    reg.MemberConsentReasonId = SelectedMemberConsentReasons.Id;
                                }
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(PassportPhotoImagePath))
                                {
                                    errorMessage += AppResources.CaptureFacialFeatures + "\n ";
                                }
                            }
                        }
                    }



                    if (!string.IsNullOrEmpty(reg.PhoneNumber))
                    {

                        var mainNorm = NormalizePhone(reg.PhoneNumber);
                        if (string.IsNullOrWhiteSpace(mainNorm))
                        {
                            errorMessage += AppResources.HouseholdTelephoneNumber + "\n";
                        }
                        else if (mainNorm.Length != 9 || !mainNorm.All(char.IsDigit))
                        {
                            errorMessage += AppResources.MobilePhoneNumberLength + "\n";
                        }

                        reg.PhoneNumber = ToFullPhone(reg.PhoneNumber);
                    }

                    if (IsHouseholdRespodentNotProvided)
                    {
                        if (SelectedHouseholdMemberIsRespondent != null)
                        {
                            if (SelectedHouseholdMemberIsRespondent.Code == "Yes")
                            {
                                if (reg.AgeInYears < 15)
                                {
                                    errorMessage += AppResources.HouseholdRespondentAgeValidation + "\n";
                                }
                                else
                                {
                                    reg.IsRespondentId = SelectedHouseholdMemberIsRespondent.Id;
                                }
                            }
                        }
                        else
                        {
                            errorMessage += AppResources.IsHouseholdMemberRespondent + "\n";
                        }
                    }

                    //Validate Duplicates
                    errorMessage += DeDUplicationMatrix(reg);

                    reg.HouseholdId = Registration.Id;

                    reg.IdentificationPhoto = IdentificationImagePath;

                    reg.PassportPhoto = PassportPhotoImagePath;

                    var validationResult = _validator.Validate(reg);



                    if (validationResult.IsValid && errorMessage == "")
                    {
                        try
                        {

                            Message = AppResources.SavingLocally;

                            if (string.IsNullOrEmpty(reg.MemberUniqueId))
                            {
                                reg.MemberUniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();
                            }

                            if (IsEdit == true)
                            {
                                await App.Database.UpdateAsync(reg);
                            }
                            else
                            {
                                //Create New Member
                                await App.Database.CreateAsync(reg);
                            }

                            var boolYesoption = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
                            var boolNooption = App.Database.SystemCodeDetailGetByCode("BA", "No");
                            if (SelectedHouseholdMemberIsRespondent != null && SelectedHouseholdMemberIsRespondent.Code == "Yes")
                            {
                                if (SelectedRelationship != null && SelectedRelationship.Code == "Self")
                                {
                                    household.IsApplicantHeadId = boolYesoption.Id;
                                }
                                else
                                {
                                    household.IsApplicantHeadId = boolNooption.Id;
                                }
                                household.ApplicantId = reg.Id;
                                household.FirstName = reg.FirstName;
                                household.MiddleName = reg.MiddleName;
                                household.LastName = reg.LastName;
                                household.OtherNames = reg.OtherNames;
                                household.IdentityNumber = reg.IdentityNumber;
                                household.IdentityTypeId = reg.IdentityTypeId;
                                household.RespondentFacialConsentId = SelectedMemberFacialConsentNote?.Id;
                                household.RespondentFingerPrintConsentId = SelectedMemberFingerprintConsentNote?.Id;
                                household.RespondentConsentReasonId = SelectedMemberConsentReasons?.Id;
                                household.IdentityTypeId = reg.IdentityTypeId;
                                household.IsApplicantHHMemberId = boolYesoption.Id;
                                household.ActivateHouseholdRespondent = true;
                                household.HouseholdApplicantProvided = true;
                                household.SurveyConsentedId = 0;
                            }

                            //update Household
                            household.ActivateDisplacement = true;
                            await App.Database.UpdateAsync(household);

                            // update the node as complete
                            var node = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "MemberUniqueId", reg.MemberUniqueId.ToString()).FirstOrDefault();
                            if (node != null)
                            {
                                node.IsComplete = true;
                                await App.Database.UpdateAsync(node);
                            }

                            //clear all the member fingerprints
                            var fingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", reg.Id.ToString());
                            if (fingerprints.Any())
                                foreach (var item in fingerprints)
                                    await App.Database.DeleteAsync(item);

                            if (MemberFingerPrints != null && MemberFingerPrints.Count() > 0)
                            {
                                foreach (var item in MemberFingerPrints)
                                {
                                    item.RespondentHouseholdId = Registration.Id;
                                    item.HouseholdMemberId = reg.Id;
                                    await App.Database.CreateAsync(item);
                                }
                            }

                            //clear all the member disabilities
                            var memberdisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", reg.Id.ToString());
                            if (memberdisabilities.Any())
                                foreach (var item in memberdisabilities)
                                    await App.Database.DeleteAsync(item);


                            //add new desabilities
                            var selecteddisabilities = GetSelectedDisabilityTypes();
                            if (selecteddisabilities.Any())
                            {
                                foreach (var item in selecteddisabilities)
                                {
                                    var selecteddisability = new RegistrationMemberDisability
                                    {
                                        MemberId = reg.Id,
                                        DisabilityTypeId = item.Id,
                                    };
                                    await App.Database.CreateAsync(selecteddisability);
                                }
                            }

                            //missing fingerreasons
                            var allreasons = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", reg.Id.ToString());
                            if (allreasons.Any())
                                foreach (var item in allreasons)
                                    App.Database.Delete(item);


                            var missingmemberfingerreasons = GetSelectedMisssingFingerPrintReasons();
                            if (missingmemberfingerreasons.Any())
                            {
                                foreach (var reason in missingmemberfingerreasons)
                                {
                                    HouseholdMemberMissingFingerPrint selectedreason = new();
                                    selectedreason.HouseholdMemberId = reg.Id;
                                    selectedreason.ReasonId = reason.Item.Id;
                                    selectedreason.RespondentHouseholdId = reg.HouseholdId;
                                    await App.Database.CreateAsync(selectedreason);
                                }
                            }



                            IsBusy = false;

                            var toast = Toast.Make(AppResources.HouseholdMemberAdedd, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                            await toast.Show();

                            bool answer = await Application.Current.MainPage.DisplayAlert("Confirm", "Have you finished adding all household members?", "Yes, proceed to Displacement", "No, add more members");
                            if (answer)
                            {
                                await MopupService.Instance.PopAsync();
                                var allmembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString()).ToList();
                                if (household != null && household.NumberOfHouseholdMembers != null && household.NumberOfHouseholdMembers != allmembers.Count)
                                {
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.OperationDeclined,
                                    message: $"There are {allmembers.Count} household members in the household family tree. You are required to provide {household.NumberOfHouseholdMembers} household members information.Please complete household member details before you proceed",
                                    AppResources.OK);
                                    return;
                                }
                                else
                                {
                                    await Shell.Current.GoToAsync($"./{nameof(HouseholdRegistrationDisplacementPage)}?{nameof(HouseholdRegistrationDisplacementPage.RegistrationId)}={Registration.Id}");

                                }
                            }
                            else
                            {

                                await MopupService.Instance.PopAsync();
                                FamilyTreeEvents.RequestRefresh(Registration.Id);
                                await Shell.Current.GoToAsync($"../{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Registration.Id}");

                                return;
                            }
                        }
                        catch (Exception e)
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert(
                            title: AppResources.CheckDataTry,
                            message: e.Message,
                            AppResources.OK);
                            return;
                        }
                    }
                    else
                    {

                        ValidateMessage = GetErrorListFromValidationResult(validationResult).Replace(" id'", "");

                        if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
                        {
                            ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
                            await App.Current.MainPage.DisplayAlert(
                           title: AppResources.CheckDataTry,
                           message: ValidateMessage,
                            AppResources.OK);
                            IsBusy = false;
                        }
                    }
                }
            }

            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.CheckDataTry,
                message: e.Message,
                AppResources.OK);
                return;
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveHouseholdRosta()
        {

            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                var reg = this.Member;
                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
                reg.DateOfBirth = DateOfBirth;

                var errorMessage = "";

                if (SelectedMasterFirstNamePopup != null && SelectedMasterFirstNamePopup?.Name != "None")
                {
                    if (SelectedMasterMiddleNamePopup != null && SelectedMasterFirstNamePopup.Name == SelectedMasterMiddleNamePopup.Name)
                    {
                        errorMessage += "First Name should not match with Middle Name \n";
                    }
                    reg.FirstName = SelectedMasterFirstNamePopup.Name;
                }
                else
                {
                    errorMessage += AppResources.MemberFirstName + "\n";
                }

                if (SelectedMasterMiddleNamePopup != null && SelectedMasterMiddleNamePopup?.Name != "None")
                {
                    if (SelectedMasterLastNamePopup != null && SelectedMasterLastNamePopup.Name == SelectedMasterMiddleNamePopup.Name)
                    {
                        errorMessage += "Second Name should not match with Third Name \n";
                    }
                    reg.MiddleName = SelectedMasterMiddleNamePopup.Name;
                }
                else
                {
                    errorMessage += AppResources.MiddleName + "\n";
                }

                if (SelectedMasterLastNamePopup != null && SelectedMasterLastNamePopup?.Name != "None")
                {
                    if (SelectedMasterFourthNamePopup != null && SelectedMasterFourthNamePopup.Name == SelectedMasterLastNamePopup.Name)
                    {
                        errorMessage += "Fourth Name should not match with Third Name \n";
                    }
                    reg.LastName = SelectedMasterLastNamePopup.Name;
                }
                else
                {
                    errorMessage += AppResources.LastName + "\n";
                }

                if (SelectedMasterFourthNamePopup != null && SelectedMasterFourthNamePopup?.Name != "None")
                {
                    reg.OtherNames = SelectedMasterFourthNamePopup.Name;
                }
                else
                {
                    errorMessage += AppResources.OtherNames + "\n";
                }


                if (!IsEdit)
                {
                    int totalhouseholds = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Registration.Id.ToString()).ToList().Count();
                    reg.SerialNumber = Convert.ToString(totalhouseholds + 1);
                }


                var dbMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "SerialNumber", Member.SerialNumber.ToString()).Where(c => c.HouseholdId == Registration.Id).Distinct().ToList();

                foreach (var item in dbMembers)
                {
                    if (item.SerialNumber != null && item.SerialNumber != Member.SerialNumber)
                    {
                        errorMessage += AppResources.UniqueMemberSerialNumber + "\n";
                    }
                }

                reg.HouseholdId = Registration.Id;


                if (errorMessage == "")
                {
                    try
                    {
                        Message = AppResources.SavingLocally;


                        if (IsEdit == true)
                        {
                            await App.Database.UpdateAsync(reg);
                            IsBusy = false;
                        }
                        else
                        {
                            await App.Database.CreateAsync(reg);
                            IsBusy = false;
                        }

                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.Success,
                        message: AppResources.HouseholdMemberAdedd,
                         AppResources.OK);


                        await Shell.Current.GoToAsync($"../../../{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={Registration.Id}");

                        return;
                    }
                    catch (Exception e)
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.CheckDataTry,
                         message: e.Message,
                         AppResources.OK);

                        return;
                    }
                }
                else
                {
                    if (errorMessage.Length > 0)
                    {
                        ValidateMessage = $"\n{errorMessage}";
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.CheckDataTry,
                        message: ValidateMessage,
                        AppResources.OK);
                        IsBusy = false;
                    }
                }
            }

            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.CheckDataTry,
                message: e.Message,
                AppResources.OK);
                return;
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
        }

        public string ValidateMemberLineageNames(RegistrationMember member)
        {
            var memberrelationship = App.Database.SystemCodeDetailGetById(Convert.ToInt32(member.RelationshipId));

            var headrelationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");

            var genderoption = App.Database.SystemCodeDetailGetByCode("Sex", "Male");

            string errormessage = string.Empty;

            var householdhead = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "RelationshipId", headrelationship.Id.ToString());
            var householdsheaddetails = householdhead.Where(x => x.SexId == genderoption.Id).FirstOrDefault();

            if (memberrelationship != null && householdsheaddetails != null && memberrelationship.Code == "Son or daughter")
            {
                if (member.FatherId != null && member.FatherId > 0)
                {
                    var fatherdetails = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "Id", member.FatherId.ToString()).FirstOrDefault();

                    if (member.MiddleName?.Trim() != fatherdetails.FirstName?.Trim())
                    {
                        errormessage += "The Member Middle Name should match with the Father First Name \n";
                    }
                    if (member.LastName?.Trim() != fatherdetails.MiddleName?.Trim())
                    {
                        errormessage += "The Member Last Name should match with the Father Middle Name \n";
                    }
                    if (member.OtherNames?.Trim() != fatherdetails.LastName?.Trim())
                    {
                        errormessage += "The Member Last Name should match with the Father FourthName \n";
                    }
                }
                else
                {
                    if (member.MiddleName?.Trim() != householdsheaddetails.FirstName?.Trim())
                    {
                        errormessage += "The Member Middle Name should match with the Household Head FirstName \n";
                    }
                    if (member.LastName?.Trim() != householdsheaddetails.MiddleName?.Trim())
                    {
                        errormessage += "The Member Last Name should match with the Household Head MiddleName \n";
                    }
                    if (member.OtherNames?.Trim() != householdsheaddetails.LastName?.Trim())
                    {
                        errormessage += "The Member Fourth Name should match with the Household Head LastName \n";
                    }
                }
            }

            if (memberrelationship != null && householdsheaddetails != null && memberrelationship.Code == "Father or mother" && member.SexId == genderoption.Id)
            {
                if (member.FatherId != null && member.FatherId > 0)
                {
                    var fatherdetails = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "Id", member.FatherId.ToString()).FirstOrDefault();

                    if (member.MiddleName?.Trim() != fatherdetails.FirstName?.Trim())
                    {
                        errormessage += "The Member Middle Name should match with the Father First Name \n";
                    }
                    if (member.LastName?.Trim() != fatherdetails.MiddleName?.Trim())
                    {
                        errormessage += "The Member Last Name should match with the Father Middle Name \n";
                    }
                    if (member.OtherNames?.Trim() != fatherdetails.LastName?.Trim())
                    {
                        errormessage += "The Member Last Name should match with the Father FourthName \n";
                    }
                }
                else
                {
                    if (member.FirstName?.Trim() != householdsheaddetails.MiddleName?.Trim())
                    {
                        errormessage += "The Member First Name should match with the Household Head MiddleName \n";
                    }
                    if (member.MiddleName?.Trim() != householdsheaddetails.LastName?.Trim())
                    {
                        errormessage += "The Member Middle Name should match with the Household Head LastName \n";
                    }
                    if (member.LastName?.Trim() != householdsheaddetails.OtherNames?.Trim())
                    {
                        errormessage += "The Member Last Name should match with the Household Head FourthName \n";
                    }
                }
            }

            if (memberrelationship != null && householdsheaddetails != null && memberrelationship.Code == "Grandfather or grandmother" && member.SexId == genderoption.Id)
            {
                if (member.FirstName?.Trim() != householdsheaddetails.MiddleName?.Trim())
                {
                    errormessage += "The Member First Name should match with the Household Head MiddleName \n";
                }
                if (member.MiddleName?.Trim() != householdsheaddetails.LastName?.Trim())
                {
                    errormessage += "The Member Middle Name should match with the Household Head LastName \n";
                }
                if (member.LastName?.Trim() != householdsheaddetails.OtherNames?.Trim())
                {
                    errormessage += "The Member Last Name should match with the Household Head FourthName \n";
                }
            }

            if (memberrelationship != null && householdsheaddetails != null && memberrelationship.Code == "Brother or sister")
            {
                if (member.MiddleName?.Trim() != householdsheaddetails.MiddleName?.Trim())
                {
                    errormessage += "The Member Middle Name should match with the Household Head MiddleName \n";
                }
                if (member.LastName?.Trim() != householdsheaddetails.LastName?.Trim())
                {
                    errormessage += "The Member Last Name should match with the Household Head LastName \n";
                }
                if (member.OtherNames?.Trim() != householdsheaddetails.OtherNames?.Trim())
                {
                    errormessage += "The Member Fourth Name should match with the Household Head FourthName \n";
                }
            }

            return errormessage;
        }

        public string DeDUplicationMatrix(RegistrationMember member)
        {
            string errorMessage = "";
            var allmembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember").ToList();
            if (allmembers != null && allmembers.Count > 0)
            {
                foreach (var item in allmembers)
                {
                    if (item.Id != member.Id)
                    {
                        if (!string.IsNullOrWhiteSpace(member.IdentityNumber) && SelectedIdenityType.Code != "NONE" && member.IdentityNumber?.Trim() == item.IdentityNumber?.Trim())
                        {
                            errorMessage += "The Member Identification Number matches with another Household Member Identification Number. Kindly provide the correct Member Unique ID Number\n";
                        }
                    }
                }
            }
            return errorMessage;
        }


        [RelayCommand]
        private async Task SaveHouseHoldMemberEducation()
        {

            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                var reg = this.Member;

                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var applicant = this.Member;

                reg.DateOfBirth = DateOfBirth;

                var errorMessage = "";

                if (!IsEdit)
                {
                    int totalhouseholds = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Registration.Id.ToString()).ToList().Count();
                    reg.SerialNumber = Convert.ToString(totalhouseholds + 1);
                }

                if (IsOver5)
                {
                    if (SelectedMemberWrite != null)
                    {
                        reg.MemberCanWriteId = SelectedMemberWrite.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.MemberCanWrite + "\n";
                    }

                    if (SelectedMemberCanRead != null)
                    {
                        reg.MemberCanReadId = SelectedMemberCanRead.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.MemberCanRead + "\n";
                    }

                    if (SelectedIsAttendingSchool != null)
                    {
                        reg.IsAttendingSchoolId = SelectedIsAttendingSchool.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.HasAttendingSchool + "\n";
                    }


                    if (SelectedIsAttendingSchool != null && SelectedIsAttendingSchool.Code == "YESBOTH" || SelectedIsAttendingSchool.Code == "YesNonQuranic")
                    {
                        if (SelectedCurrentSchoolLevel != null)
                        {
                            reg.CurrentSchoolLevelId = SelectedCurrentSchoolLevel.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.CurrentSchoolLevel + "\n";
                        }
                    }
                    else
                    {
                        if (SelectedAttendedSchool != null)
                        {
                            reg.HasAttendedSchoolId = SelectedAttendedSchool.Id;

                            if (SelectedHighestAttendedSchoolLevel != null)
                            {
                                reg.HighestSchoolLevelId = SelectedHighestAttendedSchoolLevel.Id;
                            }

                            if (SelectedAttendedSchool.Code == "YESBOTH" || SelectedAttendedSchool.Code == "YesNonQuranic")
                            {
                                if (SelectedHighestAttendedSchoolLevel != null)
                                {
                                    reg.HighestSchoolLevelId = SelectedHighestAttendedSchoolLevel.Id;
                                }
                                else
                                {
                                    errorMessage += AppResources.HighSchoolLevelId + "\n";
                                }
                            }
                        }
                    }
                }
                var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Father or mother");

                int checkNumberofParents = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "RelationshipId", relationship.Id.ToString()).ToList().Where(c => c.HouseholdId == Registration.Id).Count();

                if (checkNumberofParents > 2)
                {
                    errorMessage += AppResources.Parentsvalidations + "\n";
                }


                var dbMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "SerialNumber", Member.SerialNumber.ToString()).Where(c => c.HouseholdId == Registration.Id).Distinct().ToList();

                foreach (var item in dbMembers)
                {
                    if (item.SerialNumber != null && item.SerialNumber != Member.SerialNumber)
                    {
                        errorMessage += AppResources.UniqueMemberSerialNumber + "\n";
                    }
                }





                reg.HouseholdId = Registration.Id;

                var validationResult = _validator.Validate(reg);


                if (validationResult.IsValid && errorMessage == "")
                {
                    try
                    {
                        Message = AppResources.SavingLocally;


                        if (IsEdit == true)
                        {
                            await App.Database.UpdateAsync(reg);

                            IsBusy = false;
                        }
                        else
                        {
                            await App.Database.CreateAsync(reg);

                            IsBusy = false;
                        }

                        IsBusy = false;

                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.Success,
                        message: AppResources.HouseholdMemberAdedd,
                        AppResources.OK);
                        return;
                    }
                    catch (Exception e)
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.CheckDataTry,
                         message: e.Message,
                         AppResources.OK);
                        return;
                    }
                }
                else
                {

                    ValidateMessage = GetErrorListFromValidationResult(validationResult).Replace(" id'", "");

                    if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
                    {
                        ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.CheckDataTry,
                        message: ValidateMessage,
                        AppResources.OK);
                        IsBusy = false;
                    }
                }
            }

            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.CheckDataTry,
                message: e.Message,
                  AppResources.OK);
                return;
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task SaveHouseHoldMemberHealth()
        {

            if (IsBusy)
                return;


            IsBusy = true;
            try
            {
                IsBusy = true;

                var reg = this.Member;

                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var applicant = this.Member;

                var errorMessage = "";

                if (!IsEdit)
                {
                    int totalhouseholds = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Registration.Id.ToString()).ToList().Count();
                    reg.SerialNumber = Convert.ToString(totalhouseholds + 1);
                }


                if (IsNotOver5)
                {
                    if (SelectedhasReceivedVaccine != null)
                    {
                        reg.HasReceivedVaccineId = SelectedhasReceivedVaccine.Id;
                    }
                }

                if (IsOver5)
                {
                    if (SelectedhasReceivedVaccine != null)
                    {
                        reg.HasReceivedVaccineId = SelectedhasReceivedVaccine.Id;
                    }
                }


                if (IsNotOver5)
                {
                    if (SelectedhasReceivedVaccine != null)
                    {
                        reg.HasReceivedVaccineId = SelectedhasReceivedVaccine.Id;
                    }
                }




                if (SelectedHasChronicillness != null)
                {
                    reg.HasChronicIllnessId = SelectedHasChronicillness.Id;
                }
                else
                {
                    errorMessage += AppResources.HasChronicillness + "\n";
                }


                if (SelectedHasHealthInsurance != null)
                {
                    reg.HasHealthInsuranceId = SelectedHasHealthInsurance.Id;
                }
                else
                {
                    errorMessage += AppResources.HasHealthInsurance + "\n";
                }


                if (Is10AndOver)
                {
                    if (reg.IsPregnantId == boleanoptionyes.Id)
                    {
                        if (SelectedReceivedPrenatalCare != null)
                        {
                            reg.HasReceivedPreNatalCareId = SelectedReceivedPrenatalCare.Id;
                        }
                    }
                }



                var dbMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "SerialNumber", Member.SerialNumber.ToString()).Where(c => c.HouseholdId == Registration.Id).Distinct().ToList();
                foreach (var item in dbMembers)
                {
                    if (item.SerialNumber != null && item.SerialNumber != Member.SerialNumber)
                    {
                        errorMessage += AppResources.UniqueMemberSerialNumber + "\n";
                    }
                }


                reg.HouseholdId = Registration.Id;

                if (IsEmploymentCheck == false)
                {
                    var completed = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
                    reg.StatusId = completed.Id;
                }


                var validationResult = _validator.Validate(reg);


                if (validationResult.IsValid && errorMessage == "")
                {
                    try
                    {

                        Message = AppResources.SavingLocally;


                        if (IsEdit == true)
                        {
                            await App.Database.UpdateAsync(reg);

                            IsBusy = false;
                        }
                        else
                        {
                            await App.Database.CreateAsync(reg);

                            IsBusy = false;
                        }


                        //clear all the member disabilities
                        var memberdisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", reg.Id.ToString());
                        if (memberdisabilities.Any())
                            foreach (var item in memberdisabilities)
                                await App.Database.DeleteAsync(item);


                        //add new desabilities
                        var selecteddisabilities = GetSelectedDisabilityTypes();
                        if (selecteddisabilities.Any())
                        {
                            foreach (var item in selecteddisabilities)
                            {
                                var selecteddisability = new RegistrationMemberDisability
                                {
                                    MemberId = reg.Id,
                                    DisabilityTypeId = item.Id,
                                };
                                await App.Database.CreateAsync(selecteddisability);
                            }
                        }

                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.Success,
                         message: AppResources.HouseholdMemberAdedd,
                         AppResources.OK);


                        return;
                    }
                    catch (Exception ex)
                    {
                        IsBusy = false;

                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.CheckDataTry,
                         message: ex.Message,
                         AppResources.OK);
                        return;
                    }
                }
                else
                {

                    ValidateMessage = GetErrorListFromValidationResult(validationResult).Replace(" id'", "");

                    if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
                    {
                        ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.CheckDataTry,
                        message: ValidateMessage,
                         AppResources.OK);
                        IsBusy = false;
                    }
                }
            }

            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.CheckDataTry,
                message: e.Message,
                AppResources.OK);
                return;
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task SaveHouseHoldEmployment()
        {

            if (IsBusy)
                return;

            IsBusy = true;

            try
            {

                var reg = this.Member;

                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var applicant = this.Member;

                var errorMessage = "";

                if (Is10AndOver)
                {
                    if (SelectedWorkedInMonth != null)
                    {
                        reg.HasWorkedInMonthId = SelectedWorkedInMonth.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.HasWorkedInMonth + "\n";
                    }

                    if (reg.HasWorkedInMonthId == boleanoptionyes.Id)
                    {
                        if (SelectedMonthActivity != null)
                        {
                            reg.MonthMainActivityId = SelectedMonthActivity.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.MonthMainActivity + "\n";
                        }


                        if (SelectedSector != null)
                        {
                            reg.SectorId = SelectedSector.Id;

                            if (SelectedSector.Code == "Agriculture")
                            {
                                if (SelectedAgriculturalActivity != null)
                                {
                                    reg.AgriculturalActivityTypeId = SelectedAgriculturalActivity.Id;
                                }
                                else
                                {
                                    errorMessage += AppResources.Agricultureactivity + "\n";
                                }
                            }
                        }
                        else
                        {
                            errorMessage += AppResources.SectorId + "\n";
                        }
                    }
                    else
                    {
                        if (SelectedJobSearching != null)
                        {
                            reg.IsJobSearchingId = SelectedJobSearching.Id;
                        }
                    }

                    if (reg.HasWorkedInYearId == boleanoptionyes.Id)
                    {
                        if (reg.MonthsWorked > 12 || reg.MonthsWorked < 1)
                        {
                            errorMessage += AppResources.MonthsRequired + "\n";
                        }
                    }
                }


                if (SelectedOwnActivities != null)
                {
                    reg.WorkedInOwnHouseholdFarmingId = SelectedOwnActivities.Id;
                }


                var dbMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "SerialNumber", Member.SerialNumber.ToString()).Where(c => c.HouseholdId == Registration.Id).Distinct().ToList();

                foreach (var item in dbMembers)
                {
                    if (item.SerialNumber != null && item.SerialNumber != Member.SerialNumber)
                    {
                        errorMessage += AppResources.UniqueMemberSerialNumber + "\n";
                    }
                }


                var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Father or mother");

                int CheckNumberofParents = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "RelationshipId", relationship.Id.ToString()).ToList().Where(c => c.HouseholdId == Registration.Id).Count();

                if (CheckNumberofParents > 1)
                {
                    errorMessage += AppResources.Parentsvalidations + "\n";
                }

                var completed = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                reg.HouseholdId = Registration.Id;

                var validationResult = _validator.Validate(reg);


                if (validationResult.IsValid && errorMessage == "")
                {
                    try
                    {

                        reg.StatusId = completed.Id;
                        Message = AppResources.SavingLocally;

                        if (IsEdit == true)
                        {
                            await App.Database.UpdateAsync(reg);
                            IsBusy = false;
                        }
                        else
                        {
                            await App.Database.CreateAsync(reg);
                            IsBusy = false;
                        }

                        IsBusy = false;

                        await App.Current.MainPage.DisplayAlert(title: AppResources.Success,
                        message: AppResources.HouseholdMemberAdedd,
                        AppResources.OK);


                        await Shell.Current.GoToAsync($"../../{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={Registration.Id}", true);

                        return;
                    }
                    catch (Exception ex)
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.CheckDataTry,
                         message: ex.Message,
                         AppResources.OK);
                        return;
                    }
                }
                else
                {

                    ValidateMessage = GetErrorListFromValidationResult(validationResult).Replace(" id'", "");

                    if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
                    {
                        ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.CheckDataTry,
                        message: ValidateMessage,
                        AppResources.OK);
                        IsBusy = false;
                    }
                }
            }

            catch (Exception ex)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.CheckDataTry,
                message: ex.Message,
                AppResources.OK);

                return;
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task DeleteMember()
        {
            try
            {
                if (IsBusy)
                    return;

                IsBusy = true;

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.CannotbeReversed, AppResources.Delete, AppResources.Cancel);

                if (confirm)
                {
                    var fingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", Member.Id.ToString());


                    if (fingers != null && fingers.Count > 0)
                    {
                        foreach (var finger in fingers)
                        {
                            await App.Database.DeleteAsync(finger);
                        }
                    }

                    App.Database.DeleteMember(Member.Id.ToString());

                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationSuccessfull,
                    message: AppResources.MemberDetailsDeleted,
                    AppResources.OK);
                    IsBusy = false;
                    await Shell.Current.GoToAsync($"../../{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={Registration.Id}");
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: ex.Message,
                 AppResources.OK);
                IsBusy = false;
                return;
            }
        }


        [RelayCommand]
        private async Task DeleteRecertificationMember()
        {
            try
            {
                if (IsBusy)
                    return;

                IsBusy = true;

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.CannotbeReversed, AppResources.Delete, AppResources.Cancel);

                if (confirm)
                {
                    App.Database.DeleteMember(Member.Id.ToString());
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationSuccessfull,
                    message: AppResources.MemberDetailsDeleted,
                    AppResources.OK);
                    IsBusy = false;
                    await Shell.Current.GoToAsync($"{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={Registration.Id}");
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: ex.Message,
                AppResources.OK);
                IsBusy = false;
                return;
            }
        }


        public static bool hasSpecialChar(string input)
        {
            string specialChar = @"\|!#$%&/()=?»«@£§€{}.-;'<>_,";
            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }
        private ImageSource _fingerImageSource;

        public ImageSource FingerImageSource
        {
            get => _fingerImageSource;
            set
            {
                if (_fingerImageSource != value)
                {
                    _fingerImageSource = value;
                    OnPropertyChanged(nameof(FingerImageSource));
                }
            }
        }


        public Byte[] imageSource;

        public Byte[] ImageSource
        {
            get { return imageSource; }
            set { SetProperty(ref imageSource, value); }
        }

        private string thumbFingerImagePath;

        public string ThumbFingerImagePath
        {
            get => thumbFingerImagePath;
            set
            {
                SetProperty(ref thumbFingerImagePath, value);
                OnPropertyChanged(nameof(thumbFingerImagePath));
            }
        }

        private string templatethumbFingerImagePath;

        public string TemplateThumbFingerImagePath
        {
            get => templatethumbFingerImagePath;
            set
            {
                SetProperty(ref templatethumbFingerImagePath, value);
                OnPropertyChanged(nameof(templatethumbFingerImagePath));
            }
        }



        private string templateleftThumbFingerImagePath;

        public string TemplateLeftThumbFingerImagePath
        {
            get => templateleftThumbFingerImagePath;
            set
            {
                SetProperty(ref templateleftThumbFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftThumbFingerImagePath));
            }
        }



        private string templaterightIndexFingerImagePath;

        public string TemplateRightIndexFingerImagePath
        {
            get => templaterightIndexFingerImagePath;
            set
            {
                SetProperty(ref templaterightIndexFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightIndexFingerImagePath));
            }
        }



        private string templateleftIndexFingerImagePath;

        public string TemplateLeftIndexFingerImagePath
        {
            get => templateleftIndexFingerImagePath;
            set
            {
                SetProperty(ref templateleftIndexFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftIndexFingerImagePath));
            }
        }



        private string templateleftMiddleFingerImagePath;

        public string TemplateLeftMiddleFingerImagePath
        {
            get => templateleftMiddleFingerImagePath;
            set
            {
                SetProperty(ref templateleftMiddleFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftMiddleFingerImagePath));
            }
        }



        private string templateleftRingFingerImagePath;

        public string TemplateLeftRingFingerImagePath
        {
            get => templateleftRingFingerImagePath;
            set
            {
                SetProperty(ref templateleftRingFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftRingFingerImagePath));
            }
        }



        private string templateleftPinkyFingerImagePath;

        public string TemplateLeftPinkyFingerImagePath
        {
            get => templateleftPinkyFingerImagePath;
            set
            {
                SetProperty(ref templateleftPinkyFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftPinkyFingerImagePath));
            }
        }



        private string templaterightIMiddleFingerImagePath;

        public string TemplateRightMiddleFingerImagePath
        {
            get => templaterightIMiddleFingerImagePath;
            set
            {
                SetProperty(ref templaterightIMiddleFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightIMiddleFingerImagePath));
            }
        }


        private string rightIRingFingerImagePath;

        public string RightIRingFingerImagePath
        {
            get => rightIRingFingerImagePath;
            set
            {
                SetProperty(ref rightIRingFingerImagePath, value);
                OnPropertyChanged(nameof(rightIRingFingerImagePath));
            }
        }

        private string templaterightIRingFingerImagePath;

        public string TemplateRightIRingFingerImagePath
        {
            get => templaterightIRingFingerImagePath;
            set
            {
                SetProperty(ref templaterightIRingFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightIRingFingerImagePath));
            }
        }



        private string templaterightPinkyFingerImagePath;

        public string TemplateRightPinkyFingerImagePath
        {
            get => templaterightPinkyFingerImagePath;
            set
            {
                SetProperty(ref templaterightPinkyFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightPinkyFingerImagePath));
            }
        }


        public Task Initialization { get; }
    }
}
