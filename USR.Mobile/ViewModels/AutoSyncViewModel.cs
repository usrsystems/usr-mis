
using Newtonsoft.Json;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;
using static USR.Mobile.Extensions.EasyMd5;

namespace USR.Mobile.ViewModels
{
    public class AutoSyncViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;
        public AutoSyncViewModel(IApi api)
        {
            _api = api;
        }
        private string message = string.Empty;
        private static int downloaded = 0;

        public string Message
        {
            get { return message; }
            set
            {
                message = value;
                OnPropertyChanged();
            }
        }

        public async Task SyncUploadEnumeratorRegistration()
        {

            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine("It looks like you are offline. Please check your internet connection and try again.");
                    return;
                }

                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "Username", Settings.UserName.ToString());

                //Enumerator Details
                var EnumeratorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());

                var EnumeratorDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", EnumeratorDetails.Id.ToString());

                var DevicesDetails = App.Database.GetTableRow<Devices>("Devices", "Id", EnumeratorDevice.DeviceId.ToString());

                var awaitingReview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");

                var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var householddata = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingReview.Id.ToString()).Where(c => c.SurveyConsentedId == consented.Id && c.TypeId == 1).ToList();

                if (householddata != null && householddata.Any())
                {
                    var toSync = householddata.Count;

                    var syncedRecords = 0;

                    List<Registration> HouseholdsHolder = new List<Registration>();

                    foreach (var item in householddata)
                    {

                        var household = (Registration)item;

                        if (household.IdentificationPhoto != null)
                        {
                            var capturedPhoto = ReadFile(household.IdentificationPhoto);

                            if (capturedPhoto != null)
                                household.IdentificationPhoto = Convert.ToBase64String(capturedPhoto);

                        }

                        List<RegistrationMember> CurrentHouseholdMembers = new List<RegistrationMember>();

                        //Supervisor Details
                        var mandatoryenumeratordetails = new SecurityCheckVM();
                        mandatoryenumeratordetails.DeviceSerial = DevicesDetails.SerialNumber;
                        mandatoryenumeratordetails.UserName = EnumeratorDetails.UserName;
                        mandatoryenumeratordetails.EnumerationAreaId = EnumeratorDetails.EnumerationAreaId;
                        mandatoryenumeratordetails.DeviceInfo = GetDeviceInfo();

                        var householdDetails = AutoMapModel.AutoMapTo<Registration, RegistrationVM>(household);

                        var AllHouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());

                        foreach (var member in AllHouseholdMembers)
                        {
                            var membercapturedPhoto = ReadFile(member.IdentificationPhoto);
                            if (membercapturedPhoto != null)
                                member.IdentificationPhoto = Convert.ToBase64String(membercapturedPhoto);


                            var passportphoto = ReadFile(member.PassportPhoto);
                            if (passportphoto != null)
                                member.PassportPhoto = Convert.ToBase64String(passportphoto);


                            member.HouseholdMemberFingerPrints = new List<HouseholdMemberFingerPrint>();

                            //Household Member Fingers
                            /*  var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());

                              if (memberfingerprints != null & memberfingerprints.Count > 0)
                              {
                                  foreach (var finger in memberfingerprints)
                                  {
                                      if (!string.IsNullOrEmpty(finger.FingerPrintJPEGImage))
                                      {
                                          var FingerPrintJPEGImagePath = ReadFile(finger.FingerPrintJPEGImage);
                                          if (FingerPrintJPEGImagePath != null)
                                              finger.FingerPrintJPEGImage = Convert.ToBase64String(FingerPrintJPEGImagePath);
                                      }

                                      if (!string.IsNullOrEmpty(finger.FingerPrintTemplate))
                                      {
                                          var FingerPrintTemplatePath = ReadFile(finger.FingerPrintTemplate);
                                          if (FingerPrintTemplatePath != null)
                                              finger.FingerPrintTemplate = Convert.ToBase64String(FingerPrintTemplatePath);
                                      }

                                      if (!string.IsNullOrEmpty(finger.FingerPrintWSQImage))
                                      {

                                          var FingerPrintWSQImagePath = ReadFile(finger.FingerPrintWSQImage);
                                          if (FingerPrintWSQImagePath != null)
                                              finger.FingerPrintWSQImage = Convert.ToBase64String(FingerPrintWSQImagePath);
                                      }

                                      if (finger != null && !string.IsNullOrEmpty(finger.FingerPrintJPEGImage) || !string.IsNullOrEmpty(finger.FingerPrintTemplate))
                                      {
                                          finger.HouseholdMemberId = member.Id;
                                          member.HouseholdMemberFingerPrints.Add(finger);
                                      }
                                  }
                              }*/

                            CurrentHouseholdMembers.Add(member);
                        }



                        var characteristics = new List<HouseholdCharacteristics>();
                        var householdcharacteristics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                        var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                        var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                        var AllhouseholdService = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                        var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Username", Settings.UserName);


                        var model = new DataSharingPostVm
                        {
                            Household = householdDetails,
                            SecurityDetails = mandatoryenumeratordetails
                        };


                        //Household Assets
                        model.Household.HouseholdAssets = new();
                        model.Household.HouseholdAssets = AllhouseholdAsset;

                        //Household Characteristics
                        model.Household.HouseholdCharacteristics = new();
                        model.Household.HouseholdCharacteristics = householdcharacteristics;

                        //Household Income
                        model.Household.HouseholdIncomes = new List<HouseholdIncome>();
                        model.Household.HouseholdIncomes = AllhouseholdIncome;

                        //Household Services
                        model.Household.HouseholdServices = new HouseholdService();
                        model.Household.HouseholdServices = AllhouseholdService;

                        //Household Members
                        model.Household.HouseholdMembers = new List<RegistrationMember>();
                        model.Household.HouseholdMembers = CurrentHouseholdMembers;


                        var jsondata = JsonConvert.SerializeObject(model);

                        var feedback = await _api.PostHouseholdRegistration(model, Settings.Current.AccessToken);

                        if (feedback.SuccessStatus == true
                            && feedback.Error == null
                            && feedback.HouseholdId != null
                            && feedback.ErrorDescription == null)
                        {

                            //Log Last Sync Date
                            Settings.Current.LastSync = DateTime.UtcNow;


                            syncedRecords += 1;

                            //Enumerator Details
                            var stats = App.Database.GetTableRows<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic");

                            if (stats != null)
                            {
                                foreach (var stat in stats)
                                {
                                    await App.Database.AddOrUpdateAsync(stat);
                                }
                            }


                            //Insert statistics
                            if (feedback.EnumeratorStatistics != null)
                            {
                                foreach (var stat in feedback.EnumeratorStatistics)
                                {
                                    await App.Database.AddOrUpdateAsync(stat);
                                }
                            }


                            var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                            if (householdAssetReg != null)
                            {

                                foreach (var item2 in householdAssetReg)
                                {
                                    await App.Database.DeleteAsync(item2);
                                }
                            }

                            var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                            if (householdIncomeReg != null)
                            {
                                foreach (var item3 in householdIncomeReg)
                                {
                                    await App.Database.DeleteAsync(item3);
                                }
                            }

                            var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                            if (householdService != null)
                            {
                                foreach (var item4 in householdService)
                                {
                                    await App.Database.DeleteAsync(item4);
                                }
                            }

                            var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                            if (householdMembers != null)
                            {
                                foreach (var item5 in householdMembers)
                                {
                                    await App.Database.DeleteAsync(item5);
                                }
                            }

                            var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                            if (householdXctics != null)
                            {
                                foreach (var item6 in householdXctics)
                                {
                                    await App.Database.DeleteAsync(item6);
                                }
                            }

                            var memberfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "Id", household.Id.ToString());
                            if (memberfingers != null)
                            {
                                foreach (var item8 in memberfingers)
                                {
                                    await App.Database.DeleteAsync(item8);
                                }
                            }

                            var householdReg = App.Database.GetTableRows<Registration>("Registration", "Id", household.Id.ToString());
                            if (householdReg != null)
                            {
                                foreach (var item7 in householdReg)
                                {
                                    await App.Database.DeleteAsync(item7);
                                }
                            }

                            //Household
                            await App.Database.DeleteAsync(item);

                            Settings.LastSync = DateTime.UtcNow;
                        }
                        else
                        {
                            Console.WriteLine("Error: " + feedback.Error);
                            continue;
                        }
                    }


                    if (syncedRecords > 0)
                    {
                        Console.WriteLine("Household Details Uploaded Successfully");
                        Settings.LastSync = DateTime.UtcNow;
                    }
                    else
                    {
                        Title = AppResources.NoDataUploaded;
                        var alertMessage = AppResources.NoApprovedRegistrationUploaded;
                        Console.WriteLine(alertMessage);
                    }
                }
                else
                {
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiated);
                }
            }
            catch (Refit.ApiException ex)
            {
                var completemessage = ex.Message.ToString();
                Console.WriteLine("Api Exception: " + completemessage);
            }
            catch (HttpRequestException ex)
            {
                var message = "HTTP Request Exception: " + ex.Message;
                var innerException = string.Empty;
                var exceptionreasons = string.Empty;
                if (ex.InnerException is System.IO.IOException ioException)
                {
                    innerException = "Inner Exception: " + ioException.Message;
                    if (ioException.Message.Contains("Connection reset by peer"))
                    {
                        exceptionreasons = "Connection reset by peer. Server may be experiencing issues.";
                    }
                }
                Console.WriteLine(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public async Task SyncDeviceLocation()
        {
            try
            {


                //Enumerator Details
                var EnumeratorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
                var EnumeratorDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", EnumeratorDetails.Id.ToString());
                var DevicesDetails = App.Database.GetTableRow<Devices>("Devices", "Id", EnumeratorDevice.DeviceId.ToString());

                //user Details
                var mandatoryenumeratordetails = new SecurityCheckVM();
                mandatoryenumeratordetails.DeviceSerial = DevicesDetails.SerialNumber;
                mandatoryenumeratordetails.UserName = EnumeratorDetails.UserName;
                mandatoryenumeratordetails.EnumerationAreaId = EnumeratorDetails.EnumerationAreaId;
                mandatoryenumeratordetails.DeviceInfo = GetDeviceInfo();



                var devicepositions = App.Database.GetTableRows<DevicePosition>("DevicePosition").ToList();
                if (devicepositions.Count > 0)
                {
                    var alldevicepositions = new List<DevicePositionViewModel>();
                    foreach (var position in devicepositions)
                    {
                        DevicePositionViewModel deviceposition = new();
                        deviceposition.GpsLatitude = position.Latitude;
                        deviceposition.GpsLongitude = position.Longitude;
                        deviceposition.GpsAccuracy = position.Accuracy;
                        deviceposition.GpsAltitude = position.Altitude;
                        deviceposition.DeviceTime = position.DeviceTime;
                        deviceposition.IsOnline = position.IsOnline;
                        alldevicepositions.Add(deviceposition);
                    }

                    if (alldevicepositions.Any())
                    {
                        var model = new TrackDeviceViewModel
                        {
                            DevicePositions = alldevicepositions,
                            SecurityDetails = mandatoryenumeratordetails
                        };

                        var feedback = await _api.TrackDevice(model, Settings.Current.AccessToken);
                        if (feedback.Code == "200" && string.IsNullOrEmpty(feedback.Error))
                        {
                            //Enumerator Details
                            var stats = App.Database.GetTableRows<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic");
                            if (stats != null)
                            {
                                foreach (var stat in stats)
                                {
                                    await App.Database.DeleteAsync(stat);
                                }
                            }

                            //Insert statistics
                            if (feedback.EnumeratorStatistics != null)
                            {
                                foreach (var stat in feedback.EnumeratorStatistics)
                                {
                                    await App.Database.AddOrUpdateAsync(stat);
                                }
                            }

                            var supervisorstats = App.Database.GetTableRows<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic");
                            if (supervisorstats != null)
                            {
                                foreach (var superstart in supervisorstats)
                                {
                                    await App.Database.DeleteAsync(superstart);
                                }
                            }

                            if (feedback.SupervisorStatistics != null)
                            {
                                foreach (var superstat in feedback.SupervisorStatistics)
                                {
                                    await App.Database.AddOrUpdateAsync(superstat);
                                }
                            }

                            foreach (var item in devicepositions)
                            {
                                await App.Database.DeleteAsync(item);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error: " + feedback.Error);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No Device Location Data to Sync");
                    }
                }
                else
                {
                    Console.WriteLine("No Device Location Data to Sync");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Posting Data" + ex.Message);

            }
        }

    }
}