using CommunityToolkit.Maui.Alerts;
using Newtonsoft.Json;
using Polly;
using Refit;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels;
using USR.Mobile.ViewModels.DataDownload;
using Xamarin.KotlinX.Coroutines;
using static Android.Graphics.ColorSpace;
using static QRCoder.PayloadGenerator;
using static USR.Mobile.Extensions.EasyMd5;

namespace USR.Mobile.Services
{
    public partial class HouseholdProcessingService : LocalBaseViewModel
    {
        private readonly IApi _api;
        private readonly FingerPrintService _fingerPrintService;
        private readonly ErrorLoggerService _errorLogService;

        public HouseholdProcessingService(IApi api)
        {
            _api = api;
            _errorLogService = new ErrorLoggerService();
            _fingerPrintService = new FingerPrintService();
        }

        public async Task UploadSupervisorDeviceRegistrationStatisticsService()
        {

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);

                    return;
                }

                var supervisorstatistics = new List<SupervisorHouseholdsStatistic>();
                var UserDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                var EnumeratorDevice = App.Database.GetTableRows<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", UserDetails.Id.ToString()).FirstOrDefault();
                var DevicesDetails = App.Database.GetTableRows<Devices>("Devices", "Id", EnumeratorDevice.DeviceId.ToString()).FirstOrDefault();
                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                if (UserDetails != null && UserDetails.RoleName == "Supervisor")
                {
                    supervisorstatistics = App.Database.GetTableRows<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic").Where(x => x.StatusId != approved.Id).ToList();
                }
                else
                {
                    return;
                }

                if (supervisorstatistics != null && supervisorstatistics.Any())
                {
                    var toSync = supervisorstatistics.Count;

                    var syncedRecords = 0;


                    foreach (var item in supervisorstatistics)
                    {
                        //enumerator details
                        item.EnumeratorId = Settings.EnumeratorId;

                        var securityordetails = new SecurityCheckVM();
                        securityordetails.DeviceSerial = DevicesDetails.SerialNumber;
                        securityordetails.UserName = UserDetails.UserName;
                        securityordetails.EnumerationAreaId = UserDetails.EnumerationAreaId;
                        securityordetails.DeviceInfo = GetDeviceInfo();

                        var devicestats = new SupervisorDeviceStatisticsVM();
                        devicestats.SupervisorDeviceHouseholdsStatistics = new SupervisorHouseholdsStatistic();
                        devicestats.SupervisorDeviceHouseholdsStatistics = item;
                        devicestats.SecurityDetails = securityordetails;

                        //var jsondata = JsonConvert.SerializeObject(item);

                        var feedback = await _api.PostSupervisorDeviceStatistics(devicestats, Settings.AccessToken);
                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            syncedRecords += 1;

                            item.StatusId = approved.Id;

                            await App.Database.UpdateAsync(item);

                            Console.WriteLine("Registration Successfully uplaoded");
                        }
                        else
                        {
                            var msg = $"Supervisor Statistics - An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";

                                Console.WriteLine(msg);
                            }

                            var log = new ErrorLogVm();
                            log.Error = "Supervisor Statistics  - Partial Data Upload";
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.ErrorDescription = msg;
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }

                        var response = "";

                        if (toSync == syncedRecords)
                        {
                            response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                        }

                        if (syncedRecords > 0)
                        {
                            var successMessage = $"{syncedRecords} of {toSync} registered logs successfully uploaded.";
                        }
                        else
                        {
                            Title = AppResources.NoDataUploaded;

                            var alertMessage = AppResources.NoApprovedRegistrationUploaded;

                            Console.WriteLine(alertMessage);
                        }
                    }
                }
                else
                {
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Supervisor Statistics - Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "Supervisor Statistics  - Refit Exception- Data Upload";
                log.ErrorDescription = errorMessage;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "Supervisor Statistics - HTTP Request Exception: " + ex.Message;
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

                //Logs
                var log = new ErrorLogVm();
                log.Error = "Supervisor Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                var message = "Supervisor Statistics - HTTP Request Exception: " + ex.Message;
                var log = new ErrorLogVm();
                log.Error = "Supervisor Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
        }

        public async Task UploadEnumeratorDeviceRegistrationStatisticsService()
        {

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);

                    return;
                }

                var enumeratorstatistics = new List<EnumeratorHouseholdsStatistic>();
                var UserDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                var EnumeratorDevice = App.Database.GetTableRows<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", UserDetails.Id.ToString()).FirstOrDefault();
                var DevicesDetails = App.Database.GetTableRows<Devices>("Devices", "Id", EnumeratorDevice.DeviceId.ToString()).FirstOrDefault();
                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                if (UserDetails != null && UserDetails.RoleName != "Supervisor")
                {
                    enumeratorstatistics = App.Database.GetTableRows<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic").Where(x => x.StatusId != approved.Id).ToList();
                }
                else
                {
                    return;
                }

                if (enumeratorstatistics != null && enumeratorstatistics.Any())
                {
                    var toSync = enumeratorstatistics.Count;

                    var syncedRecords = 0;

                    foreach (var item in enumeratorstatistics)
                    {
                        //enumerator details
                        var securityordetails = new SecurityCheckVM();
                        securityordetails.DeviceSerial = DevicesDetails.SerialNumber;
                        securityordetails.UserName = UserDetails.UserName;
                        securityordetails.EnumerationAreaId = UserDetails.EnumerationAreaId;
                        securityordetails.DeviceInfo = GetDeviceInfo();

                        var devicestats = new EnumeratorDeviceStatisticsVM();
                        devicestats.EnumeratorDeviceHouseholdsStatistics = new EnumeratorHouseholdsStatistic();
                        devicestats.EnumeratorDeviceHouseholdsStatistics = item;
                        devicestats.SecurityDetails = securityordetails;

                        item.EnumeratorId = Settings.EnumeratorId;

                        // var jsondata = JsonConvert.SerializeObject(devicestats);

                        var feedback = await _api.PostEnumeratorDeviceStatistics(devicestats, Settings.AccessToken);

                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            syncedRecords += 1;

                            item.StatusId = approved.Id;
                            await App.Database.UpdateAsync(item);

                            Console.WriteLine("Registration Successfully uplaoded");
                        }
                        else
                        {
                            var msg = $"Enumerator Statistics - An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";
                                Console.WriteLine(msg);
                            }

                            var log = new ErrorLogVm();
                            log.Error = "Partial Data Upload";
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.ErrorDescription = msg;
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }

                        var response = "";

                        if (toSync == syncedRecords)
                        {
                            response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                        }

                        if (syncedRecords > 0)
                        {
                            var successMessage = $"{syncedRecords} of {toSync} registered logs successfully uploaded.";
                        }
                        else
                        {
                            Title = AppResources.NoDataUploaded;
                            var alertMessage = AppResources.NoApprovedRegistrationUploaded;
                            Console.WriteLine(alertMessage);
                        }
                    }
                }
                else
                {
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Enumerator Statistics - Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "Enumerator Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = errorMessage;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "Enumerator Statistics - HTTP Request Exception: " + ex.Message;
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

                //Logs
                var log = new ErrorLogVm();
                log.Error = "Enumerator Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Enumerator Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = $"Enumerator Statistics - There was an issues uploading data -"+ ex.Message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
        }

        public async Task UploadEnumeratorShadowingService()
        {
            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);
                    return;
                }

                var SupervisorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                if (SupervisorDetails != null && SupervisorDetails.RoleName != "Supervisor")
                {
                    return;
                }

                var shadowingQZ = App.Database.GetTableRows<EnumeratorShadowingCheckList>("EnumeratorShadowingCheckList").ToList();
                if (shadowingQZ != null && shadowingQZ.Any())
                {
                    var toSync = shadowingQZ.Count;

                    var syncedRecords = 0;

                    foreach (var item in shadowingQZ)
                    {
                        var enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());

                        //var jsondata = JsonConvert.SerializeObject(item);

                        var feedback = await _api.PostEnumeratorShadowing(item, Settings.AccessToken);
                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            //last data upload date
                            Settings.LastSync = DateTime.UtcNow;
                            enumerator.LastDataSyncDate = DateTime.UtcNow;
                            enumerator.TotalHouseholds++;
                            await App.Database.UpdateAsync(enumerator);

                            syncedRecords += 1;

                            //Household
                            await App.Database.DeleteAsync(item);
                        }
                        else
                        {
                            var msg = $"Enumerator Statistics - An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {
                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";
                                Console.WriteLine(msg);
                            }
                            var log = new ErrorLogVm();
                            log.Error = "Enumerator Statistics - Partial Enumerator Shadowing Data Upload";
                            log.ErrorDescription = msg;
                            log.EnumeratorId = Settings.EnumeratorId;
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                        Console.WriteLine(response);
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered households successfully uploaded.";
                        Console.WriteLine(successMessage);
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
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "Enumerator Statistics - Refit Exception- Data Upload";
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = errorMessage;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "Enumerator Statistics - HTTP Request Exception: " + ex.Message;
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
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Enumerator Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = message;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                //Logs
                var message = "Enumerator Statistics - HTTP Request Exception: " + ex.Message;
                var log = new ErrorLogVm();
                log.Error = "Enumerator Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
        }


        public async Task UploadRegistrationErrorLogsService()
        {

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);
                    return;
                }

                var householdserrorlogs = App.Database.GetTableRows<RegistrationErrorLog>("RegistrationErrorLog").ToList();
                if (householdserrorlogs != null && householdserrorlogs.Any())
                {
                    var toSync = householdserrorlogs.Count;

                    var syncedRecords = 0;

                    foreach (var item in householdserrorlogs)
                    {
                        item.EnumeratorId = Settings.EnumeratorId;

                        // var jsondata = JsonConvert.SerializeObject(item);

                        var feedback = await _api.PostRegistrationErrorLogs(item, Settings.AccessToken);
                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            syncedRecords += 1;

                            //Household
                            await App.Database.DeleteAsync(item);

                            Console.WriteLine("Registration Logs Successfully uplaoded");
                        }
                        else
                        {
                            var msg = $"Error Logs Statistics - An Error Occurred during error logs upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";
                                Console.WriteLine(msg);
                            }
                            var log = new ErrorLogVm();
                            log.Error = "Error Logs Statistics- Partial Data Upload";
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.ErrorDescription = msg;
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered logs successfully uploaded.";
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
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "Error Logs Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = errorMessage;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "Error Logs Statistics - HTTP Request Exception: " + ex.Message;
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
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Error Logs Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Error Logs Statistics - Refit Exception- Data Upload";
                log.ErrorDescription = $"There was an error uploading data -" + ex.Message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
        }
        public async Task CheckMobileAppversionService()
        {
            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);
                    return;
                }

                var feedback = await _api.GetAppVersion();
                if (!string.IsNullOrEmpty(feedback))
                {
                    if (feedback != AppInfo.Version.ToString())
                    {
                        Settings.ServerAppVersion = feedback;
                        Console.WriteLine("App Version is outdated or please update.");
                    }
                    else
                    {
                        Settings.ServerAppVersion = AppInfo.VersionString;
                        Console.WriteLine("App Version is valid");
                    }
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"App Version - Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "App Version - Refit Exception- Data Upload";
                log.ErrorDescription = errorMessage;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "App Version - HTTP Request Exception: " + ex.Message + ' ' + ex.InnerException;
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

                //Logs
                var log = new ErrorLogVm();
                log.Error = "App Version - Refit Exception- Checking App Version";
                log.ErrorDescription = $"There was an error checking app version - " + message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                //Logs
                var log = new ErrorLogVm();
                log.Error = "App Version - Exception-Checking App Version";
                log.ErrorDescription = ex.Message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
        }

        public async Task UploadEnumerationAreaClosureService()
        {

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);
                    return;
                }

                var SupervisorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                if (SupervisorDetails != null && SupervisorDetails.RoleName != "Supervisor")
                {
                    return;
                }

                var enumerationareaclosure = App.Database.GetTableRows<EnumerationAreaClosure>("EnumerationAreaClosure").ToList();
                if (enumerationareaclosure != null && enumerationareaclosure.Any())
                {
                    var toSync = enumerationareaclosure.Count;

                    var syncedRecords = 0;

                    foreach (var item in enumerationareaclosure)
                    {
                        var feedback = await _api.CloseRegistrationEnumerationArea(item, Settings.AccessToken);

                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            syncedRecords += 1;

                            await App.Database.DeleteAsync(item);

                            Console.WriteLine("Enumeration Area Closed Successfully");
                        }
                        else
                        {
                            var msg = $"Enumeration Area Closure - An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";
                                Console.WriteLine(msg);
                            }
                            var log = new ErrorLogVm();
                            log.Error = "Enumeration Area Closure Issue";
                            log.ErrorDescription = msg;
                            log.EnumeratorId = Settings.EnumeratorId;
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";

                        Console.WriteLine(response);
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered households successfully uploaded.";
                        Console.WriteLine(successMessage);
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
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Enumeration Area Closure - Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "Enumeration Area Closure - Refit Exception- Data Upload";
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = errorMessage;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "Enumeration Area Closure - HTTP Request Exception: " + ex.Message;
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

                //Logs
                var log = new ErrorLogVm();
                log.Error = "Enumeration Area Closure - Http Request Exception- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Enumeration Area Closure - Exception- Data Upload";
                log.ErrorDescription = $"There was an issue uploading enumeration closure details"+ ex.Message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
        }
        public async Task UploadDeclinedHouseholdRegistrationService()
        {

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    Console.WriteLine(AppResources.OfflineText);
                    return;
                }

                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                var declinedhouseholds = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration", "StatusId", approved.Id.ToString()).ToList();
                var SupervisorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                if (SupervisorDetails != null && SupervisorDetails.RoleName != "Supervisor")
                {
                    return;
                }

                if (declinedhouseholds != null && declinedhouseholds.Any())
                {
                    var toSync = declinedhouseholds.Count;

                    var syncedRecords = 0;

                    foreach (var item in declinedhouseholds)
                    {
                        var enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());

                        //var jsondata = JsonConvert.SerializeObject(item);

                        var feedback = await _api.PostDeclinedRegistration(item, Settings.AccessToken);
                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            //last data upload date
                            Settings.LastSync = DateTime.UtcNow;

                            //supervisor Details
                            var supervisorstatistics = App.Database.GetTableRow<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic", "HouseholdUniqueId", item.UniqueId.ToString());

                            //save Enumerator Statistics
                            if (supervisorstatistics != null)
                            {
                                supervisorstatistics.CreatedOn = DateTime.UtcNow;
                                supervisorstatistics.UploadedOn = DateTime.UtcNow;
                                await App.Database.UpdateAsync(supervisorstatistics);
                            }
                            else
                            {
                                supervisorstatistics = new SupervisorHouseholdsStatistic
                                {
                                    EnumeratorId = item.EnumeratorId,
                                    EnumerationAreaId = item.EnumerationAreaId,
                                    HouseholdUniqueId = item.UniqueId,
                                    UploadedOn = DateTime.UtcNow,
                                    CreatedOn = DateTime.UtcNow
                                };
                                await App.Database.CreateAsync(supervisorstatistics);
                            }

                            syncedRecords += 1;

                            //Household
                            await App.Database.DeleteAsync(item);

                            Console.WriteLine("Data Shared Successfully");
                        }
                        else
                        {
                            var msg = $"Declined Data Upload - An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";
                                Console.WriteLine(msg);
                            }
                            var log = new ErrorLogVm();
                            log.Error = "Declined Data Upload - Partial Data Upload";
                            log.ErrorDescription = msg;
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.HouseholdHead = item.ApplicantFullName;
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";

                        Console.WriteLine(response);
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered households successfully uploaded.";
                        Console.WriteLine(successMessage);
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
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Declined Data Upload -  Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                var log = new ErrorLogVm();
                log.Error = "Declined Data Upload - Refit Exception- Data Upload";
                log.ErrorDescription = errorMessage;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (HttpRequestException ex)
            {
                var message = "Declined Data Upload -  HTTP Request Exception: " + ex.Message;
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
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Declined Data Upload - Http RequestException- Data Upload";
                log.ErrorDescription = message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            catch (Exception ex)
            {
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Declined Data Upload - Refit Exception- Data Upload";
                log.ErrorDescription = $"There was an issue uploading declined households -"+ ex.Message;
                log.EnumeratorId = Settings.EnumeratorId;
                await _errorLogService.AddLogErrorAsync(log);
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public async Task UploadHouseholdRegistrationService()
        {


            var processingMessage = new StringBuilder();

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    return;
                }

                processingMessage.AppendLine("Started Processing Uploads: Step 0");
               
                //check if user is logged in 
                if (string.IsNullOrEmpty(Settings.UserName))
                {
                    var log = new ErrorLogVm
                    {
                        Error = "Missing User Details - Data Upload Error",
                        ErrorDescription = $"User is not logged in or UserName is empty/null.{processingMessage}",
                        EnumeratorId = Settings.EnumeratorId
                    };
                    await _errorLogService.AddLogErrorAsync(log);
                    return;
                }


                //supervisor Details
                var SupervisorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                if (SupervisorDetails == null)
                {
                    var log = new ErrorLogVm();
                    log.Error = "Missing User Details - Data Upload Error";
                    log.ErrorDescription = $"User Details is null — Enumerator/Supervisor not found in database.{processingMessage}";
                    log.EnumeratorId = Settings.EnumeratorId;
                    await _errorLogService.AddLogErrorAsync(log);
                    return;
                }

                processingMessage.AppendLine("Retrieved Supervisor Details: Step 1");

                if (SupervisorDetails != null && !string.Equals(SupervisorDetails.RoleName, "Supervisor", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                var EnumeratorDevice = App.Database.GetTableRows<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", SupervisorDetails.Id.ToString()).FirstOrDefault();
                if (EnumeratorDevice == null)
                {
                    var log = new ErrorLogVm();
                    log.Error = "Missing Supervisor Device Details - Data Upload Error";
                    log.ErrorDescription = $"Enumerator Device is null — No linked device found for supervisor.{processingMessage}";
                    log.EnumeratorId = Settings.EnumeratorId;
                    await _errorLogService.AddLogErrorAsync(log);
                    return;
                }

                processingMessage.AppendLine("Retrieved Enumerator Assigned Device Details: Step 2");

                if (EnumeratorDevice == null || EnumeratorDevice.DeviceId == 0)
                {
                    var log = new ErrorLogVm
                    {
                        Error = "Missing or Invalid Device ID - Data Upload Error",
                        ErrorDescription = $"Enumerator Device exists but DeviceId is 0 or invalid.{processingMessage}",
                        EnumeratorId = Settings.EnumeratorId
                    };
                    await _errorLogService.AddLogErrorAsync(log);
                    return;
                }

                var DevicesDetails = App.Database.GetTableRows<Devices>("Devices", "Id", EnumeratorDevice.DeviceId.ToString()).FirstOrDefault();
                if (DevicesDetails == null)
                {
                    var log = new ErrorLogVm();
                    log.Error = "Missing Device Details - Data Upload Error";
                    log.ErrorDescription = $"Devices Details is null — Device not found in database.{processingMessage}";
                    log.EnumeratorId = Settings.EnumeratorId;
                    await _errorLogService.AddLogErrorAsync(log);
                    return;
                }
               
                processingMessage.AppendLine("Retrieved Assigned Device Details: Step 3");

                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                var awaitingReview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                if (approved == null || awaitingReview == null || consented == null)
                {
                    await _errorLogService.AddLogErrorAsync(new ErrorLogVm
                    {
                        Error = "Missing System Code Details",
                        ErrorDescription = $"One or more of approved, awaitingReview, or consented codes returned null.{processingMessage}",
                        EnumeratorId = Settings.EnumeratorId
                    });
                    return;
                }


                var declinedhouseholds = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration").Count();
                var rejecteddata = App.Database.GetTableRows<Registration>("Registration").Where(c => c.StatusId != approved.Id && c.StatusId != awaitingReview.Id && c.SurveyConsentedId == consented.Id && c.TypeId == 1).ToList();
                var pendingreviews = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingReview.Id.ToString()).Where(c => c.SurveyConsentedId == consented.Id && c.TypeId == 1).ToList();
                //var householddata = App.Database.GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString()).Where(c => c.SurveyConsentedId == consented.Id && c.TypeId == 1).ToList();

                processingMessage.AppendLine("Retrieved Device Level Household Statitsics: Step 4");



                //var householdIds = App.Database.GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString())
                //            .Where(c => c.SurveyConsentedId == consented.Id && c.TypeId == 1 )
                //            .OrderBy(c => c.PossibleDuplicateId) 
                //            .ThenBy(c => c.Id)
                //            .Select(c => c.Id)
                //            .ToList();

                var householdIds = App.Database
                    .GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString())
                    .Where(c => c.SurveyConsentedId == consented.Id && c.TypeId == 1)
                    .OrderBy(c => Guid.NewGuid())       
                    .Select(c => c.Id)
                    .ToList();


                processingMessage.AppendLine($"Retrieved Device Level Approved Households. A total of {householdIds.Count()} Households to be looped: Step 5");


                if (householdIds != null && householdIds.Any())
                {
                    var toSync = householdIds.Count;

                    var syncedRecords = 0;

                    var width = Constants.ImageWidth;

                    var height = Constants.ImageHeight;

                    List<Registration> HouseholdsHolder = new List<Registration>();
                    
                    processingMessage.AppendLine("Starting upload process for household registrations.  Step 6");

                    foreach (var householdId in householdIds)
                    {
                        var household = App.Database.GetTableRow<Registration>("Registration", "Id", householdId.ToString());
                        if (household == null)
                        {
                            processingMessage.AppendLine($"Household {householdId} not found. Skipped. Step 7");
                            continue;
                        }

                        processingMessage.AppendLine($"Retrieved Household Details.Applicant Name {household.ApplicantFullName}: Step 8");
                       
                        try
                        {

                            if (!string.IsNullOrEmpty(household.IdentificationPhoto))
                            {
                                var capturedPhoto = ReadFile(household.IdentificationPhoto);
                                if (capturedPhoto != null )
                                {
                                    capturedPhoto = ImageResizer.ResizeImageAndroid(capturedPhoto, width, height);
                                    if (capturedPhoto != null && capturedPhoto.Length > 0)
                                    {
                                        household.IdentificationPhoto = Convert.ToBase64String(capturedPhoto);

                                        Array.Clear(capturedPhoto, 0, capturedPhoto.Length);
                                        capturedPhoto = null;
                                    }
                                }
                            }

                            processingMessage.AppendLine($"Prepared IdentificationPhoto Photo.Applicant Name {household.ApplicantFullName}: Step 9");

                            if (!string.IsNullOrEmpty(household.TrackingSlipPhoto))
                            {
                                var trackingSlipPhoto = ReadFile(household.TrackingSlipPhoto);
                                if (trackingSlipPhoto != null)
                                {
                                    trackingSlipPhoto = ImageResizer.ResizeImageAndroid(trackingSlipPhoto, width, height);
                                    if (trackingSlipPhoto != null && trackingSlipPhoto.Length > 0)
                                    {
                                        household.TrackingSlipPhoto = Convert.ToBase64String(trackingSlipPhoto);
                                      
                                        Array.Clear(trackingSlipPhoto, 0, trackingSlipPhoto.Length);
                                        trackingSlipPhoto = null;
                                    }
                                }

                            }

                            processingMessage.AppendLine($"Prepared TrackingSlipPhoto Photo.Applicant Name {household.ApplicantFullName}: Step 10");

                            if (!string.IsNullOrEmpty(household.HouseholdStructurePhoto))
                            {
                                var structure = ReadFile(household.HouseholdStructurePhoto);
                                if (structure != null)
                                {
                                    structure = ImageResizer.ResizeImageAndroid(structure, width, height);
                                    if (structure != null && structure.Length > 0)
                                    {
                                        household.HouseholdStructurePhoto = Convert.ToBase64String(structure);

                                        Array.Clear(structure, 0, structure.Length);
                                        structure = null;
                                    }
                                }

                                // Force minor cleanup between heavy ops
                                GC.Collect();
                            }

                            processingMessage.AppendLine($"Prepared HouseholdStructurePhoto Photo.Applicant Name {household.ApplicantFullName}: Step 11");

                            //Household Respondent Fingers
                            household.RespondentFingerprints = new List<HouseholdMemberFingerPrint>();
                            var respondentfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                            if (respondentfingerprints != null && respondentfingerprints.Count > 0)
                            {
                                foreach (var finger in respondentfingerprints)
                                {
                                    if (!string.IsNullOrEmpty(finger.Bmp))
                                    {
                                        var FingerPrintJPEGImagePath = ReadFile(finger.Bmp);
                                        if (FingerPrintJPEGImagePath != null && FingerPrintJPEGImagePath.Length > 0)
                                        {
                                            finger.Bmp = Convert.ToBase64String(FingerPrintJPEGImagePath);

                                            Array.Clear(FingerPrintJPEGImagePath, 0, FingerPrintJPEGImagePath.Length);
                                            FingerPrintJPEGImagePath = null;
                                        }
                                    }

                                    if (!string.IsNullOrEmpty(finger.Wsq))
                                    {
                                        var FingerPrintTemplatePath = ReadFile(finger.Wsq);
                                        if (FingerPrintTemplatePath != null && FingerPrintTemplatePath.Length > 0)
                                        {
                                            finger.Wsq = Convert.ToBase64String(FingerPrintTemplatePath);

                                            Array.Clear(FingerPrintTemplatePath, 0, FingerPrintTemplatePath.Length);
                                            FingerPrintTemplatePath = null;
                                        }
                                    }

                                    if (!string.IsNullOrEmpty(finger.Iso))
                                    {

                                        var FingerPrintWSQImagePath = ReadFile(finger.Iso);
                                        if (FingerPrintWSQImagePath != null && FingerPrintWSQImagePath.Length > 0)
                                        {
                                            finger.Iso = Convert.ToBase64String(FingerPrintWSQImagePath);
                                            
                                            Array.Clear(FingerPrintWSQImagePath, 0, FingerPrintWSQImagePath.Length);
                                            FingerPrintWSQImagePath = null;
                                        }
                                    }

                                    if (finger != null)
                                    {
                                        finger.RespondentHouseholdId = household.Id;
                                        household.RespondentFingerprints.Add(finger);
                                    }

                                    // light GC inside heavy loops
                                    GC.Collect();
                                }
                                //Clean memory
                                GC.Collect();
                            }

                            processingMessage.AppendLine($"Prepared Respondent Fingerprints Photo.Applicant Name {household.ApplicantFullName}: Step 12");

                            //Household Respondent Missing Fingers
                            household.RespondentMissingFingerprints = new List<HouseholdMemberMissingFingerPrint>();
                            var respondentmissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                            if (respondentmissingfingerprints != null && respondentmissingfingerprints.Count > 0)
                            {
                                foreach (var missingfinger in respondentmissingfingerprints)
                                {
                                    missingfinger.RespondentHouseholdId = household.Id;
                                    household.RespondentMissingFingerprints.Add(missingfinger);
                                }
                            }


                            List<RegistrationMember> MainHouseholdMembers = new List<RegistrationMember>();

                            //Supervisor Details
                            var mandatoryenumeratordetails = new SecurityCheckVM();
                            mandatoryenumeratordetails.DeviceSerial = DevicesDetails.SerialNumber;
                            mandatoryenumeratordetails.UserName = SupervisorDetails.UserName;
                            mandatoryenumeratordetails.EnumerationAreaId = SupervisorDetails.EnumerationAreaId;
                            mandatoryenumeratordetails.DeviceInfo = GetDeviceInfo();
                            mandatoryenumeratordetails.TotalApprovedHouseholds = householdIds.Count;
                            mandatoryenumeratordetails.TotalApprovedHouseholds = Math.Max((householdIds?.Count ?? 0) - syncedRecords, 0);
                            mandatoryenumeratordetails.HouseholdsPendingReviews = pendingreviews.Count;
                            mandatoryenumeratordetails.TotalDeclinedHouseholds = declinedhouseholds;
                            mandatoryenumeratordetails.TotalRejectedHouseholds = rejecteddata.Count;

                            var householdDetails = AutoMapModel.AutoMapTo<Registration, RegistrationVM>(household);

                            var AllHouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());

                            foreach (var member in AllHouseholdMembers)
                            {
                                if (!string.IsNullOrEmpty(member.IdentificationPhoto))
                                {
                                    var membercapturedPhoto = ReadFile(member.IdentificationPhoto);
                                    if (membercapturedPhoto != null)
                                    {
                                        membercapturedPhoto = ImageResizer.ResizeImageAndroid(membercapturedPhoto, width, height);
                                        member.IdentificationImage = null;
                                        member.PassportImage = null;
                                        if (membercapturedPhoto != null && membercapturedPhoto.Length > 0)
                                        {
                                            member.IdentificationPhoto = Convert.ToBase64String(membercapturedPhoto);
                                            
                                            Array.Clear(membercapturedPhoto, 0, membercapturedPhoto.Length);
                                            membercapturedPhoto = null;
                                        }

                                    }
                                }

                                if (!string.IsNullOrEmpty(member.PassportPhoto))
                                {
                                    var passportphoto = ReadFile(member.PassportPhoto);
                                    if (passportphoto != null)
                                    {
                                        member.PassportImage = null;

                                        passportphoto = ImageResizer.ResizeImageAndroid(passportphoto, width, height);
                                        if (passportphoto != null && passportphoto.Length > 0)
                                        {
                                            member.PassportPhoto = Convert.ToBase64String(passportphoto);
                                            
                                            Array.Clear(passportphoto, 0, passportphoto.Length);
                                            passportphoto = null;
                                        }
                                    }
                                }

                                GC.Collect();


                                //Member Disabilities
                                member.MemberDisabilities = new List<RegistrationMemberDisability>();

                                var memberdisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", member.Id.ToString());
                                member.MemberDisabilities = memberdisabilities;

                                member.HouseholdMemberFingerPrints = new List<HouseholdMemberFingerPrint>();
                                //Household Member Fingers
                                var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());

                                if (memberfingerprints != null && memberfingerprints.Count > 0)
                                {
                                    foreach (var finger in memberfingerprints)
                                    {
                                        if (!string.IsNullOrEmpty(finger.Bmp))
                                        {
                                            var FingerPrintJPEGImagePath = ReadFile(finger.Bmp);
                                            if (FingerPrintJPEGImagePath != null && FingerPrintJPEGImagePath.Length > 0)
                                            {
                                                finger.Bmp = Convert.ToBase64String(FingerPrintJPEGImagePath);
                                               
                                                Array.Clear(FingerPrintJPEGImagePath, 0, FingerPrintJPEGImagePath.Length);
                                                FingerPrintJPEGImagePath = null;
                                            }
                                        }

                                        if (!string.IsNullOrEmpty(finger.Wsq))
                                        {
                                            var FingerPrintTemplatePath = ReadFile(finger.Wsq);
                                            if (FingerPrintTemplatePath != null && FingerPrintTemplatePath.Length > 0)
                                            {
                                                finger.Wsq = Convert.ToBase64String(FingerPrintTemplatePath);
                                                Array.Clear(FingerPrintTemplatePath, 0, FingerPrintTemplatePath.Length);
                                                FingerPrintTemplatePath = null;
                                            }
                                        }

                                        if (!string.IsNullOrEmpty(finger.Iso))
                                        {

                                            var FingerPrintWSQImagePath = ReadFile(finger.Iso);
                                            if (FingerPrintWSQImagePath != null && FingerPrintWSQImagePath.Length > 0)
                                            {
                                                finger.Iso = Convert.ToBase64String(FingerPrintWSQImagePath);
                                                Array.Clear(FingerPrintWSQImagePath, 0, FingerPrintWSQImagePath.Length);
                                                FingerPrintWSQImagePath = null;
                                            }
                                        }

                                        if (finger != null)
                                        {
                                            finger.HouseholdMemberId = member.Id;
                                            finger.RespondentHouseholdId = member.HouseholdId;
                                            member.HouseholdMemberFingerPrints.Add(finger);
                                        }

                                        GC.Collect();
                                    }

                                    //Clean memory
                                    GC.Collect(); 
                                }


                                member.HouseholdMemberMissingFingerPrints = new List<HouseholdMemberMissingFingerPrint>();
                                //Household Member Missing Fingers
                                var membermissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", member.Id.ToString());
                                if (membermissingfingerprints != null && membermissingfingerprints.Count > 0)
                                {
                                    foreach (var missingfinger in membermissingfingerprints)
                                    {
                                        missingfinger.HouseholdMemberId = member.Id;
                                        missingfinger.RespondentHouseholdId = member.HouseholdId;
                                        member.HouseholdMemberMissingFingerPrints.Add(missingfinger);
                                    }
                                }

                                MainHouseholdMembers.Add(member);
                            }

                            processingMessage.AppendLine($"Prepared Household Members Details.Applicant Name {household.ApplicantFullName}: Step 13");


                            var characteristics = new List<HouseholdCharacteristics>();

                            var householdcharacteristics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                            var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                            var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                            var AllhouseholdService = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                            var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName);
                            var proposednames = App.Database.GetTableRows<ProposedMasterName>("ProposedMasterName");
                            var HouseholdRandomResponses = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString()).ToList();
                            var HouseholdFamilyTrees = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", household.Id.ToString()).ToList();
                            var HouseholdApprovalEntries = App.Database.GetTableRows<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", household.Id.ToString()).ToList();


                            var model = new DataSharingPostVm
                            {
                                Household = householdDetails,
                                ProposedNames = proposednames,
                                SecurityDetails = mandatoryenumeratordetails
                            };


                            //Household Assets
                            model.Household.HouseholdAssets = new();

                            if (AllhouseholdAsset != null && AllhouseholdAsset.Any())
                            {
                                foreach (var asset in AllhouseholdAsset)
                                {
                                    if (!string.IsNullOrEmpty(asset.AssetPhoto))
                                    {
                                        var assetimagephoto = ReadFile(asset.AssetPhoto);
                                        if (assetimagephoto != null)
                                        {
                                            assetimagephoto = ImageResizer.ResizeImageAndroid(assetimagephoto, width, height);
                                            if (assetimagephoto != null && assetimagephoto.Length > 0)
                                            {
                                                asset.AssetPhoto = Convert.ToBase64String(assetimagephoto);
                                                
                                                Array.Clear(assetimagephoto, 0, assetimagephoto.Length);
                                                assetimagephoto = null;
                                            }
                                            
                                        }

                                        GC.Collect();
                                    }

                                    model.Household.HouseholdAssets.Add(asset);
                                }
                            }

                            processingMessage.AppendLine($"Prepared Household Assets with Photos.Applicant Name {household.ApplicantFullName}: Step 14");

                            //Household Random Survey Responses
                            model.Household.RandomSurveyResponses = new();
                            model.Household.RandomSurveyResponses = HouseholdRandomResponses;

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
                            model.Household.HouseholdMembers = MainHouseholdMembers;


                            //Household Family Tree
                            model.Household.HouseholdFamilyTrees = new List<HouseholdFamilyTree>();
                            model.Household.HouseholdFamilyTrees = HouseholdFamilyTrees;

                            //Household Approval Entries
                            model.Household.HouseholdApprovalEntries = new List<HouseholdApprovalEntry>();
                            model.Household.HouseholdApprovalEntries = HouseholdApprovalEntries;

                            processingMessage.AppendLine($"Prepared Household Payload Ready for Deployment.Applicant Name {household.ApplicantFullName}: Step 15");

                            //&& model.Household.HouseholdCharacteristics != null && model.Household.HouseholdServices != null && model.Household.HouseholdMembers != null

                            if (model.Household != null)
                            {
                                try
                                {
                                    processingMessage.AppendLine($"Payload Sent to the Registration Endpoint App Payload Construction was Successfull.Applicant Name {household.ApplicantFullName}: Step 16");
                                
                                    var feedback =  await _api.PostHouseholdRegistration(model, Settings.Current.AccessToken);
                                    if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                                    {

                                        //clear error messages all seems to be cool.
                                        processingMessage.Clear();


                                        Settings.LastSync = DateTime.UtcNow;
                                        SupervisorDetails.LastDataSyncDate = DateTime.UtcNow;
                                        await App.Database.UpdateAsync(SupervisorDetails);
                                        syncedRecords += 1;


                                        //Supervisor Details
                                        var supervisorstatistics = App.Database.GetTableRow<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic", "HouseholdUniqueId", model.Household.UniqueId.ToString());
                                        //Save Enumerator Statistics
                                        if (supervisorstatistics != null)
                                        {
                                            supervisorstatistics.CreatedOn = DateTime.UtcNow;
                                            supervisorstatistics.UploadedOn = DateTime.UtcNow;
                                            supervisorstatistics.HouseholdSize = model.Household.HouseholdMembers.Count();
                                            await App.Database.UpdateAsync(supervisorstatistics);
                                        }
                                        else
                                        {
                                            supervisorstatistics = new SupervisorHouseholdsStatistic
                                            {
                                                SupervisorId = Settings.EnumeratorId,
                                                EnumeratorId = model.Household.EnumeratorId,
                                                EnumerationAreaId = model.Household.EnumerationAreaId,
                                                HouseholdUniqueId = model.Household.UniqueId,
                                                UploadedOn = DateTime.UtcNow,
                                                HouseholdSize = model.Household.HouseholdMembers.Count()
                                            };
                                            await App.Database.CreateAsync(supervisorstatistics);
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

                                        var memberfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString());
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
                                        var householdtree = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", household.Id.ToString());
                                        if (householdtree != null)
                                        {
                                            foreach (var item8 in householdtree)
                                            {
                                                await App.Database.DeleteAsync(item8);
                                            }
                                        }

                                        var householdresponses = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString());
                                        if (householdresponses != null)
                                        {
                                            foreach (var item9 in householdresponses)
                                            {
                                                await App.Database.DeleteAsync(item9);
                                            }
                                        }

                                        var respondentfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString());
                                        if (respondentfingers != null)
                                        {
                                            foreach (var finger in respondentfingers)
                                            {
                                                await App.Database.DeleteAsync(finger);
                                            }
                                        }

                                        var respondentmissingfingers = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString());
                                        if (respondentmissingfingers != null)
                                        {
                                            foreach (var misingfinger in respondentmissingfingers)
                                            {
                                                await App.Database.DeleteAsync(misingfinger);
                                            }
                                        }


                                        await App.Database.DeleteAsync(household);

                                        //clear memmory
                                        GC.Collect();
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrWhiteSpace(feedback?.ErrorDescription) && feedback.ErrorDescription.Contains("tracking number", StringComparison.OrdinalIgnoreCase))
                                        {

                                            var possibledataissue = App.Database.SystemCodeDetailGetByCode("RR", "Data Quality Issues");
                                            if (possibledataissue != null)
                                            {
                                                household.PossibleDuplicateId = possibledataissue.Id;
                                                await App.Database.AddOrUpdateAsync(household);
                                            }
                                        }
                                         
                                       var msg = $"Approved Household Data - An Error Occurred during data upload.\nReason : {feedback?.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                                      
                                        //Logs
                                        var log = new ErrorLogVm();
                                        log.Error = "Approved Household Data - Automatic Data Upload Error";
                                        log.ErrorDescription = $"There was ane error uploading household details - Applicant Name {household.ApplicantFullName} - Error Message  {msg}";
                                        log.EnumeratorId = Settings.EnumeratorId;
                                        log.HouseholdHead = household.ApplicantFullName;
                                        await _errorLogService.AddLogErrorAsync(log);

                                        continue;
                                    }
                                }
                                finally
                                {
                                    GC.Collect();
                                }
                            }
                            else
                            {

                                // reset the approved record back to pending approval.
                                household.StatusId = awaitingReview.Id;
                                await App.Database.AddOrUpdateAsync(household);

                                //Logs
                                var log = new ErrorLogVm();
                                log.Error = "Approved Household Data - Automatic Data Upload Error";
                                log.ErrorDescription = $"Approved Household Data - Incomplete Household Data. Some Household Information is missing. This has been updated back to pending. Applicant Name {household.ApplicantFullName}";
                                log.EnumeratorId = Settings.EnumeratorId;
                                log.HouseholdHead = household.ApplicantFullName;
                                await _errorLogService.AddLogErrorAsync(log);

                                GC.Collect();

                                continue;

                            }
                        }
                        catch (Refit.ApiException ex)
                        {
                            var errorMessage = $"Approved Household Data - Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n Processing Steps:{processingMessage}";

                            //Logs
                            var log = new ErrorLogVm();
                            log.Error = "Approved Household Data - Refit Exception - Data Upload";
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.ErrorDescription = $"Approved Household Data - Household Details could not be synced,Error Message:\n {errorMessage}. Applicant Household Details {household.ApplicantFullName}";
                            await _errorLogService.AddLogErrorAsync(log);

                            continue;
                        }
                        catch (SocketException ex)
                        {
                            var log = new ErrorLogVm
                            {
                                Error = "Approved Household Data - Socket Exception - Data Upload",
                                ErrorDescription = $"Approved Household Data - Network socket closed: {ex.Message}. Possibly network reset or timeout.Applicant Household Details {household.ApplicantFullName}",
                                EnumeratorId = Settings.EnumeratorId
                            };
                            await _errorLogService.AddLogErrorAsync(log);
                            continue;
                        }
                        catch (Exception ex)
                        {
                            //Logs
                            var log = new ErrorLogVm();
                            log.Error = "Approved Household Data - Automatic Data Upload Error";
                            log.ErrorDescription = $"Approved Household Data - There was an error uploading household data.{ex.Message}.Applicant Household Details {household.ApplicantFullName}";
                            log.EnumeratorId = Settings.EnumeratorId;

                            await _errorLogService.AddLogErrorAsync(log);

                            continue;
                        }
                        finally
                        {
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                        }
                    }
                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";

                        Console.WriteLine(response);
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered households successfully uploaded.";
                        Console.WriteLine(successMessage);
                        Settings.LastSync = DateTime.UtcNow;
                    }
                    else
                    {
                        Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                    }
                }
                else
                {
                    Console.WriteLine(AppResources.HouseholdRegistrationsNotInitiatedAlert);
                }
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Approved Household Data - Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n Processing Steps:{processingMessage}";
            
                //Logs
                var log = new ErrorLogVm();
                log.Error = "Approved Household Data - Refit Exception - Data Upload";
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = $"Approved Household Data - Household Details could not be synced,Error Message:\n {errorMessage}";
                await _errorLogService.AddLogErrorAsync(log);

                GC.Collect();
            }
            catch (HttpRequestException ex)
            {
                var message = "Approved Household Data - HTTP Request Exception:- " + ex.Message + ' ' + ex.InnerException + "STACK TRACE" + ex.StackTrace;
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

                //Logs
                var log = new ErrorLogVm();
                log.Error = "Approved Household Data - Http Request Exception- Data Upload";
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = $"Approved Household Data - The Household Upload failed, Household Details could not be  synced. Please try again later.{message}-\n{innerException}\n{exceptionreasons} \n Processing Steps:{processingMessage}";
                await _errorLogService.AddLogErrorAsync(log);

                GC.Collect();
            }
            catch (SocketException ex)
            {
                var message = "Approved Household Data - Socket Exception:- " + ex.Message + ' ' + ex.InnerException +' '+ "STACK TRACE" + ex.StackTrace + "Processing Steps:" + processingMessage;
                var log = new ErrorLogVm
                {
                    Error = "Approved Household Data - Socket Exception - Data Upload",
                    ErrorDescription = $"Approved Household Data - Network socket closed: {message}. Possibly network reset or timeout.",
                    EnumeratorId = Settings.EnumeratorId
                };
                await _errorLogService.AddLogErrorAsync(log);
                GC.Collect();
            }
            catch (Exception ex)
            {
                var message = new StringBuilder();

                message.AppendLine($"[APPROVED DATA UPLOAD MESSAGE] {ex.Message}");

                if (ex.InnerException != null)
                {
                    message.AppendLine($"[INNER TYPE] {ex.InnerException.GetType()}");
                    message.AppendLine($"[INNER MESSAGE] {ex.InnerException.Message}");
                    message.AppendLine($"[INNER STACKTRACE] {ex.InnerException.StackTrace ?? "No Inner StackTrace available."}");
                }
                else
                {
                    message.AppendLine("[INNER EXCEPTION] None");
                }

                message.AppendLine($"[APPROVED DATA UPLOAD EXCEPTION TYPE] {ex.GetType()}");
                message.AppendLine($"[APPROVED DATA UPLOAD STACKTRACE] {ex.StackTrace ?? "No StackTrace captured. (Possibly Release build or async task.)"}");
                message.AppendLine($"[APPROVED DATA UPLOAD SOURCE] {ex.Source ?? "No Source available."}");
                message.AppendLine($"[APPROVED DATA UPLOAD TIME] {DateTime.Now:G}");
                message.AppendLine($"[APPROVED DATA UPLOAD TIME] {DateTime.Now:G}");
                message.AppendLine($"APPROVED DATA UPLOAD PROCESSING STEP {processingMessage}");

                var log = new ErrorLogVm
                {
                    Error = "Approved Data Upload - Data Upload Exception",
                    EnumeratorId = Settings.EnumeratorId,
                    ErrorDescription = message.ToString()
                };

                await _errorLogService.AddLogErrorAsync(log);

                GC.Collect();
                GC.WaitForPendingFinalizers(); 
            }
        }


        public async Task<DataExchangeResponse> ProccesesSharedHousehold(Registration registration)
        {
            var dataExchangeResponse = new DataExchangeResponse();

            try
            {
                //registration.HouseholdServices != null
                if (registration != null
                    && registration.HouseholdMembers != null  && registration.HouseholdMembers.Any() && registration.HouseholdCharacteristics != null
                    && registration.HouseholdFamilyTrees != null
                    && registration.HouseholdFamilyTrees.Any())
                {


                    ////check previous days approved data
                    var supervisor = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                    var approvedstatus = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");
                    var lastapprovedhouseholds = App.Database.GetTableRows<Registration>("Registration", "StatusId", approvedstatus.Id.ToString()).OrderByDescending(x => x.SurveyDate).FirstOrDefault();
                    if (supervisor != null && supervisor.RoleName == "Supervisor")
                    {
                        var lastsyncedenumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", supervisor.Id.ToString())
                             .Where(x => x.LastDataSyncDate != null).OrderByDescending(x => x.LastDataSyncDate).FirstOrDefault();

                        var maxofflinedays = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "SUPERVISOR.DATASHARING.MAXDAYS").FirstOrDefault()?.Value ?? "1";
                        if (lastsyncedenumerator != null && (DateTime.Today - Convert.ToDateTime(lastsyncedenumerator.LastDataSyncDate)).TotalDays > Convert.ToInt32(maxofflinedays))
                        {
                            dataExchangeResponse.Error = "Access Denied";
                            dataExchangeResponse.ErrorDescription = $"Supervisor still have approved households pending submission to the Server. You cannot proceed with any data exchange  untill supervisor share data to the Server.More than {maxofflinedays} day(s) have passed since last synchronization.";

                            //Logs
                            var log = new ErrorLogVm();
                            log.Error = "Access Denied-Supervisor still have approved households";
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                            await _errorLogService.AddLogErrorAsync(log);
                            return dataExchangeResponse;
                        }
                    }


                    var maxdatasharingdays = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "SUPERVISOR.DATASHARING.MAXDAYS").FirstOrDefault()?.Value ?? "1";
                    if (supervisor != null)
                    {
                        var lastsyncedenumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "SupervisorId", supervisor.Id.ToString())
                             .Where(x => x.LastDataSyncDate != null).OrderByDescending(x => x.LastDataSyncDate).FirstOrDefault();
                        if (lastsyncedenumerator != null && lastsyncedenumerator.Id != registration.EnumeratorId && (DateTime.Today - Convert.ToDateTime(lastsyncedenumerator.LastDataSyncDate)).TotalDays > Convert.ToInt32(maxdatasharingdays))
                        {
                            dataExchangeResponse.Error = "Access Denied";
                            dataExchangeResponse.ErrorDescription = $"You cannot receive data from any other Enumerators untill you receive data from {lastsyncedenumerator.FullName}. He/She has not synced data for a period of {maxdatasharingdays} Days.More than {maxdatasharingdays} day(s) have passed since last synchronization. The last Synchronization was on {lastsyncedenumerator.LastDataSyncDate}";

                            //Logs
                            var log = new ErrorLogVm();
                            log.Error = "Access Denied- Enumertor not Shared Data";
                            log.EnumeratorId = Settings.EnumeratorId;
                            log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                            await _errorLogService.AddLogErrorAsync(log);
                            return dataExchangeResponse;
                        }
                    }

                    var approved = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");
                    var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
                    var incorrectrejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
                    var incompleterejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");
                    var household = await App.Database.GetTableRowAsync<Registration>("Registration", "UniqueId", registration.UniqueId.ToString());
                    if (household != null)
                    {
                        if (rejected.Id == household.StatusId || household.StatusId == incorrectrejected.Id || household.StatusId == incompleterejected.Id
                            || household.StatusId == approved.Id)
                        {
                            dataExchangeResponse.HouseholdUniqueId = registration.UniqueId;
                            dataExchangeResponse.ApplicantFullName = registration.ApplicantFullName;
                            return dataExchangeResponse;
                        }
                    }


                    //Check Possible Duplicates
                    registration.PossibleDuplicateId = DetectDuplicateHouseholdMembers(registration.HouseholdMembers);

                    if (registration.IdentificationImage != null)
                    {
                        string fileName = Guid.CreateVersion7() + "_" + "identityPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                        fileName += ".jpg";

                        string filePath = await _fingerPrintService.SaveImageAsync(registration.IdentificationImage, fileName);

                        registration.IdentificationPhoto = filePath;
                    }

                    if (registration.HouseholdStructureImage != null)
                    {
                        string fileName = Guid.CreateVersion7() + "_" + "householdstructurePhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                        fileName += ".jpg";

                        string filePath = await _fingerPrintService.SaveImageAsync(registration.HouseholdStructureImage, fileName);

                        registration.HouseholdStructurePhoto = filePath;
                    }

                    if (registration.TrackingSlipPhotoBytes != null)
                    {
                        string fileName = Guid.CreateVersion7() + "_" + "trackingslipPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                        fileName += ".jpg";

                        string filePath = await _fingerPrintService.SaveImageAsync(registration.TrackingSlipPhotoBytes, fileName);

                        registration.TrackingSlipPhoto = filePath;
                    }

                    registration.OtherPhoneNumber = ToFullPhone(registration.OtherPhoneNumber);
                    registration.PhoneNumber = ToFullPhone(registration.PhoneNumber);


                    var awaitingApproval = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
                    var recheckhousehold = await App.Database.GetTableRowAsync<Registration>("Registration", "UniqueId", registration.UniqueId.ToString());
                    if (recheckhousehold != null)
                    {
                        if (awaitingApproval.Id == recheckhousehold.StatusId)
                        {
                            await DeleteHouseholdRecord(recheckhousehold);
                            //insert a fresh
                            await App.Database.CreateAsync(registration);
                        }
                        else
                        {
                            dataExchangeResponse.HouseholdUniqueId = registration.UniqueId;
                            dataExchangeResponse.ApplicantFullName = registration.ApplicantFullName;
                        }
                    }
                    else
                    {
                        //save household
                        await App.Database.CreateAsync(registration);
                    }


                    //Household Respondent Finger Prints
                    if (registration.RespondentFingerprints != null && registration.RespondentFingerprints.Any())
                    {
                        foreach (var respondentfinger in registration.RespondentFingerprints)
                        {
                            if (respondentfinger.BmpImage != null)
                            {
                                var base64Bmp = await _fingerPrintService.SaveImageAsync(respondentfinger.BmpImage, $"{registration.UniqueId}_{respondentfinger.FingerTypeCode}", "bmp");
                                respondentfinger.Bmp = base64Bmp;
                            }

                            if (respondentfinger.IsoImage != null)
                            {
                                var base64Iso = await _fingerPrintService.SaveImageAsync(respondentfinger.IsoImage, $"{registration.UniqueId}_{respondentfinger.FingerTypeCode}", "fmr");
                                respondentfinger.Iso = base64Iso;
                            }

                            if (respondentfinger.WsqImage != null)
                            {
                                var base64Wsq = await _fingerPrintService.SaveImageAsync(respondentfinger.WsqImage, $"{registration.UniqueId}_{respondentfinger.FingerTypeCode}", "wsq");
                                respondentfinger.Wsq = base64Wsq;
                            }
                            respondentfinger.Id = 0;
                            respondentfinger.RespondentHouseholdId = registration.Id;
                            await App.Database.CreateAsync(respondentfinger);
                        }
                    }


                    if (registration.RespondentMissingFingerprints != null && registration.RespondentMissingFingerprints.Any())
                    {
                        foreach (var missingfinger in registration.RespondentMissingFingerprints)
                        {
                            missingfinger.Id = 0;
                            missingfinger.RespondentHouseholdId = registration.Id;
                            await App.Database.CreateAsync(missingfinger);
                        }
                    }

                    if (registration.HouseholdCharacteristics != null)
                    {
                        registration.HouseholdCharacteristics.HouseholdId = registration.Id;
                        await App.Database.CreateAsync(registration.HouseholdCharacteristics);
                    }


                    if (registration.HouseholdAssets != null && registration.HouseholdAssets.Count > 0)
                    {
                        foreach (var asset in registration.HouseholdAssets)
                        {
                            if (asset.AssetPhotoBytes != null)
                            {
                                string fileName = Guid.CreateVersion7() + "_" + "assetPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                fileName += ".jpg";

                                string filePath = await _fingerPrintService.SaveImageAsync(asset.AssetPhotoBytes, fileName);
                                asset.AssetPhoto = filePath;
                            }
                            asset.Id = 0;
                            asset.HouseholdId = registration.Id;
                            await App.Database.CreateAsync(asset);
                        }
                    }

                    if (registration.HouseholdIncomes != null && registration.HouseholdIncomes.Count > 0)
                    {
                        foreach (var income in registration.HouseholdIncomes)
                        {
                            income.Id = 0;
                            income.HouseholdId = registration.Id;
                            await App.Database.CreateAsync(income);
                        }
                    }
                    if (registration.HouseholdServices != null)
                    {
                        registration.HouseholdServices.Id = 0;
                        registration.HouseholdServices.HouseholdId = registration.Id;
                        await App.Database.CreateAsync(registration.HouseholdServices);
                    }


                    //approval comments
                    if (registration.HouseholdApprovalComments != null && registration.HouseholdApprovalComments.Count > 0)
                    {
                        foreach (var approval in registration.HouseholdApprovalComments)
                        {
                            approval.Id = 0;
                            approval.HouseholdId = registration.Id;
                            await App.Database.CreateAsync(approval);
                        }
                    }

                    //approval comments
                    if (registration.RandomSurveyResponses != null && registration.RandomSurveyResponses.Count > 0)
                    {
                        foreach (var responses in registration.RandomSurveyResponses)
                        {
                            var question = App.Database.GetTableRows<CRFQuestion>("CRFQuestion", "Id", responses.QuestionId.ToString()).FirstOrDefault();
                            if (question != null && question.QuestionCode == "HouseholdTelephoneNumber" && !string.IsNullOrEmpty(responses.ResponseValue))
                            {
                                responses.ResponseValue = ToFullPhone(responses.ResponseValue.ToString());
                            }
                            responses.Id = 0;
                            responses.HouseholdId = registration.Id;
                            await App.Database.CreateAsync(responses);
                        }
                    }

                    //household trees 
                    if (registration.HouseholdFamilyTrees != null && registration.HouseholdFamilyTrees.Count > 0)
                    {
                        foreach (var responses in registration.HouseholdFamilyTrees)
                        {
                            responses.Id = 0;
                            responses.HouseholdId = registration.Id;
                            await App.Database.CreateAsync(responses);
                        }
                    }



                    //Names dictionary
                    var availableNames = App.Database.GetTableRows<MasterName>("MasterName")
                                        .Select(x => x.Name?.Trim())
                                        .Where(x => !string.IsNullOrWhiteSpace(x))
                                        .ToHashSet(StringComparer.OrdinalIgnoreCase);


                    if (registration.HouseholdMembers != null && registration.HouseholdMembers.Count > 0)
                    {
                        foreach (var member in registration.HouseholdMembers)
                        {
                            member.PhoneNumber = ToFullPhone(member.PhoneNumber);

                            if (member.IdentificationImage != null)
                            {
                                string fileName = Guid.CreateVersion7() + "_" + "identityPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                fileName += ".jpg";

                                string filePath = await _fingerPrintService.SaveImageAsync(member.IdentificationImage, fileName);

                                member.IdentificationPhoto = filePath;
                            }

                            if (member.PassportImage != null)
                            {
                                string fileName = Guid.CreateVersion7() + "_" + "PassportPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                fileName += ".jpg";

                                string filePath = await _fingerPrintService.SaveImageAsync(member.PassportImage, fileName);

                                member.PassportPhoto = filePath;
                            }

                            // List of names from the member to check against the existing ones
                            var namesToCheck = new[]
                            {
                                member.FirstName,
                                member.MiddleName,
                                member.LastName,
                                member.OtherNames,
                                member.MotherFirstName,
                                member.MotherMiddleName,
                                member.MotherLastName,
                                member.MotherOtherNames
                            };

                            //Name to be availlabe in  names dictionary
                            foreach (var name in namesToCheck)
                            {
                                var trimmedName = name?.Trim();

                                if (!string.IsNullOrWhiteSpace(trimmedName) && !availableNames.Contains(trimmedName))
                                {
                                    await App.Database.AddOrUpdateProposedName(trimmedName, Settings.EnumeratorId);
                                    // Add the name to HashSet to prevent adding again during this loop
                                    availableNames.Add(trimmedName);
                                }
                            }

                            var applicant = registration.HouseholdMembers.Where(x => x.Id == registration.ApplicantId).FirstOrDefault();

                            member.Id = 0;
                            member.HouseholdId = registration.Id;
                            await App.Database.CreateAsync(member);


                            if (member.MemberUniqueId != null && applicant != null && applicant.MemberUniqueId == member.MemberUniqueId)
                            {
                                registration.ApplicantId = member.Id;
                                await App.Database.AddOrUpdateAsync(registration);
                            }

                            //Household member Finger Prints
                            if (member.HouseholdMemberFingerPrints != null && member.HouseholdMemberFingerPrints.Any())
                            {
                                foreach (var memberfinger in member.HouseholdMemberFingerPrints)
                                {
                                    if (memberfinger.BmpImage != null)
                                    {
                                        var base64Bmp = await _fingerPrintService.SaveImageAsync(memberfinger.BmpImage, $"{member.MemberUniqueId}_{memberfinger.FingerTypeCode}", "bmp");
                                        memberfinger.Bmp = base64Bmp;
                                    }

                                    if (memberfinger.IsoImage != null)
                                    {
                                        var base64Iso = await _fingerPrintService.SaveImageAsync(memberfinger.IsoImage, $"{member.MemberUniqueId}_{memberfinger.FingerTypeCode}", "fmr");
                                        memberfinger.Iso = base64Iso;
                                    }

                                    if (memberfinger.WsqImage != null)
                                    {
                                        var base64Wsq = await _fingerPrintService.SaveImageAsync(memberfinger.WsqImage, $"{member.MemberUniqueId}_{memberfinger.FingerTypeCode}", "wsq");
                                        memberfinger.Wsq = base64Wsq;
                                    }

                                    memberfinger.Id = 0;
                                    memberfinger.HouseholdMemberId = member.Id;
                                    memberfinger.RespondentHouseholdId = member.HouseholdId;
                                    await App.Database.CreateAsync(memberfinger);
                                }
                            }

                            if (member.HouseholdMemberMissingFingerPrints != null && member.HouseholdMemberMissingFingerPrints.Any())
                            {
                                foreach (var missingfinger in member.HouseholdMemberMissingFingerPrints)
                                {
                                    missingfinger.Id = 0;
                                    missingfinger.HouseholdMemberId = member.Id;
                                    await App.Database.CreateAsync(missingfinger);
                                }
                            }

                            //disabilities
                            if (member.MemberDisabilities != null && member.MemberDisabilities.Count > 0)
                            {
                                foreach (var disability in member.MemberDisabilities)
                                {
                                    disability.Id = 0;
                                    disability.MemberId = member.Id;
                                    await App.Database.CreateAsync(disability);
                                }
                            }
                        }

                        dataExchangeResponse.HouseholdUniqueId = registration.UniqueId;
                        dataExchangeResponse.ApplicantFullName = registration.ApplicantFullName;


                        //Update Last Enumerator Activity
                        var enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", registration.EnumeratorId.ToString()).FirstOrDefault();
                        if (enumerator != null)
                        {
                            enumerator.LastDataSyncDate = DateTime.UtcNow;
                            enumerator.LastActivityDate = DateTime.UtcNow;
                            await App.Database.UpdateAsync(enumerator);
                        }

                        // check if the logged in user is a supervisor
                        var loggedinUser = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString()).FirstOrDefault();
                        if (loggedinUser != null && loggedinUser.RoleName == "Supervisor")
                        {
                            //Supervisor Statistics
                            var supervisorstatistics = App.Database.GetTableRow<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic", "HouseholdUniqueId", registration.UniqueId.ToString());
                            if (supervisorstatistics != null)
                            {
                                supervisorstatistics.CreatedOn = DateTime.UtcNow;
                                supervisorstatistics.HouseholdSize = registration.HouseholdMembers.Count();
                                await App.Database.UpdateAsync(supervisorstatistics);
                            }
                            else
                            {
                                supervisorstatistics = new SupervisorHouseholdsStatistic
                                {
                                    EnumeratorId = registration.EnumeratorId,
                                    EnumerationAreaId = registration.EnumerationAreaId,
                                    HouseholdUniqueId = registration.UniqueId,
                                    SupervisorId = loggedinUser.Id,
                                    CreatedOn = DateTime.UtcNow,
                                    HouseholdSize = registration.HouseholdMembers.Count()
                                };
                                await App.Database.CreateAsync(supervisorstatistics);
                            }
                        }

                        //return response
                        return dataExchangeResponse;
                    }
                    else
                    {
                        //remove inserted household missing
                        dataExchangeResponse.Error = "Missing Household Members";
                        dataExchangeResponse.ErrorDescription = "The Household is missing the Household members. Please try again";

                        //Logs
                        var log = new ErrorLogVm();
                        log.Error = dataExchangeResponse.Error;
                        log.EnumeratorId = Settings.EnumeratorId;
                        log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                        await _errorLogService.AddLogErrorAsync(log);

                        //Delete the Household
                        await DeleteHouseholdRecord(registration);
                        return dataExchangeResponse;
                    }

                }
                else
                {

                    dataExchangeResponse.Error = "Missing Household";
                    dataExchangeResponse.ErrorDescription = "The Household information is missing. Ensure all the Household Information has been completed. Enumerator shared incomplete records . Please try again later.";
                    //Logs
                    var log = new ErrorLogVm();
                    log.Error = dataExchangeResponse.Error;
                    log.EnumeratorId = Settings.EnumeratorId;
                    log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                    await _errorLogService.AddLogErrorAsync(log);

                    return dataExchangeResponse;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                await DeleteHouseholdRecord(registration);

                dataExchangeResponse.Error = "Error Processing the Household";
                dataExchangeResponse.ErrorDescription = "There was an error processing the househld information is missing. Please try again" + ex.Message;

                //Logs
                var log = new ErrorLogVm();
                log.Error = dataExchangeResponse.Error;
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                await _errorLogService.AddLogErrorAsync(log);

                return dataExchangeResponse;
            }
        }

        public async Task<DataExchangeResponse> ProcesessDeclinedHousehold(DeclinedRegistration registration)
        {
            var dataExchangeResponse = new DataExchangeResponse();

            try
            {
                ////check previous days approved data
                var approvedstatus = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                var lastdeclinedhouseholds = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration", "StatusId", approvedstatus.Id.ToString())
                   .OrderByDescending(x => x.SurveyDate).FirstOrDefault();

                var maxofflinedays = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "SUPERVISOR.DATASHARING.MAXDAYS").FirstOrDefault()?.Value ?? "1";

                if (lastdeclinedhouseholds != null && (DateTime.Today - Convert.ToDateTime(lastdeclinedhouseholds.SurveyDate)).TotalDays > Convert.ToInt32(maxofflinedays))
                {
                    dataExchangeResponse.HouseholdUniqueId = registration.UniqueId;
                    dataExchangeResponse.Error = "Access Denied";
                    dataExchangeResponse.ErrorDescription = $"Supervisor still have declined households pending submission to the Server. You cannot proceed with any data exchange  untill supervisor share data to the Server.More than {maxofflinedays} day(s) have passed since last synchronization.";

                    //Logs
                    var log = new ErrorLogVm();
                    log.Error = dataExchangeResponse.Error;
                    log.EnumeratorId = Settings.EnumeratorId;
                    log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                    await _errorLogService.AddLogErrorAsync(log);

                    return dataExchangeResponse;
                }

                if (registration != null)
                {
                    //check if the record already exists--delete the record
                    var household = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration", "UniqueId", registration.UniqueId.ToString()).FirstOrDefault();
                    if (household != null)
                    {
                        await App.Database.DeleteAsync(household);
                    }

                    await App.Database.CreateAsync(registration);

                    dataExchangeResponse.HouseholdUniqueId = registration.UniqueId;
                    dataExchangeResponse.ApplicantFullName = registration.ApplicantFullName;

                    //Update Last Enumerator Activity
                    var enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", registration.EnumeratorId.ToString()).FirstOrDefault();
                    if (enumerator != null)
                    {
                        enumerator.LastDataSyncDate = DateTime.UtcNow;
                        enumerator.LastActivityDate = DateTime.UtcNow;
                        await App.Database.UpdateAsync(enumerator);
                    }

                    // check if the logged in user is a supervisor
                    var loggedinUser = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString()).FirstOrDefault();
                    if (loggedinUser != null && loggedinUser.RoleName == "Supervisor")
                    {
                        //Supervisor Statistics
                        var supervisorstatistics = App.Database.GetTableRow<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic", "HouseholdUniqueId", registration.UniqueId.ToString());
                        if (supervisorstatistics != null)
                        {
                            supervisorstatistics.CreatedOn = DateTime.UtcNow;
                            supervisorstatistics.UploadedOn = DateTime.UtcNow;
                            supervisorstatistics.DeclinedRegistration = true;
                            await App.Database.UpdateAsync(supervisorstatistics);
                        }
                        else
                        {
                            supervisorstatistics = new SupervisorHouseholdsStatistic
                            {
                                EnumeratorId = registration.EnumeratorId,
                                EnumerationAreaId = registration.EnumerationAreaId,
                                DeclinedRegistration = true,
                                HouseholdUniqueId = registration.UniqueId
                            };
                            await App.Database.CreateAsync(supervisorstatistics);
                        }
                    }

                    return dataExchangeResponse;
                }
                else
                {
                    dataExchangeResponse.Error = "Missing Household";
                    dataExchangeResponse.ErrorDescription = "The Household information is missing. Please try again";

                    //Logs
                    var log = new ErrorLogVm();
                    log.Error = dataExchangeResponse.Error;
                    log.EnumeratorId = Settings.EnumeratorId;
                    log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                    await _errorLogService.AddLogErrorAsync(log);
                    return dataExchangeResponse;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                dataExchangeResponse.Error = "Error Processing the Household";
                dataExchangeResponse.ErrorDescription = "There was an error processing the househld information is missing. Please try again" + ex.Message;

                //Logs
                var log = new ErrorLogVm();
                log.Error = dataExchangeResponse.Error;
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                await _errorLogService.AddLogErrorAsync(log);

                return dataExchangeResponse;
            }
        }
        public async Task<List<Registration>> GetEnumeratorRejectedHouseholds(string UserName)
        {
            var dataExchangeResponse = new DataExchangeResponse();
            List<Registration> RejectedHouseholds = new();

            try
            {
                var enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", UserName.ToString()).FirstOrDefault();
                if (enumerator == null)
                {
                    return RejectedHouseholds;
                }

                //Household Records to be shared
                var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
                var incorrectrejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
                var incompleterejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");

                var householdsrecords = new List<Registration>();

                householdsrecords = App.Database.GetTableRows<Registration>("Registration").Where(x => x.EnumeratorId == enumerator.EnumeratorId && (x.StatusId == rejected.Id || x.StatusId == incorrectrejected.Id || x.StatusId == incompleterejected.Id)).ToList();

                //complete Households registrations
                if (householdsrecords != null && householdsrecords.Any())
                {
                    foreach (var household in householdsrecords)
                    {
                        if (!string.IsNullOrEmpty(household.IdentificationPhoto))
                        {
                            var IdPhoto = ReadFile(household.IdentificationPhoto);
                            if (IdPhoto != null)
                                household.IdentificationImage = IdPhoto;
                        }

                        if (!string.IsNullOrEmpty(household.HouseholdStructurePhoto))
                        {
                            var structurephoto = ReadFile(household.HouseholdStructurePhoto);
                            if (structurephoto != null)
                                household.HouseholdStructureImage = structurephoto;
                        }

                        if (!string.IsNullOrEmpty(household.TrackingSlipPhoto))
                        {
                            var slipphoto = ReadFile(household.TrackingSlipPhoto);
                            if (slipphoto != null)
                                household.TrackingSlipPhotoBytes = slipphoto;
                        }

                        household.RespondentMissingFingerprints = new List<HouseholdMemberMissingFingerPrint>();

                        //Household Respondent Missing Fingers
                        var respondentmissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                        if (respondentmissingfingerprints != null && respondentmissingfingerprints.Count > 0)
                        {
                            foreach (var missingfinger in respondentmissingfingerprints)
                            {
                                missingfinger.RespondentHouseholdId = household.Id;
                                household.RespondentMissingFingerprints.Add(missingfinger);
                            }
                        }

                        //Household Respondent Fingers
                        household.RespondentFingerprints = new List<HouseholdMemberFingerPrint>();
                        var respondentfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                        if (respondentfingerprints != null && respondentfingerprints.Any())
                        {
                            foreach (var finger in respondentfingerprints)
                            {
                                if (!string.IsNullOrEmpty(finger.Bmp))
                                {
                                    var FingerPrintJPEGImagePath = ReadFile(finger.Bmp);
                                    if (FingerPrintJPEGImagePath != null)
                                        finger.BmpImage = FingerPrintJPEGImagePath;
                                }

                                if (!string.IsNullOrEmpty(finger.Wsq))
                                {
                                    var FingerPrintTemplatePath = ReadFile(finger.Wsq);
                                    if (FingerPrintTemplatePath != null)
                                        finger.WsqImage = FingerPrintTemplatePath;
                                }

                                if (!string.IsNullOrEmpty(finger.Iso))
                                {

                                    var FingerPrintWSQImagePath = ReadFile(finger.Iso);
                                    if (FingerPrintWSQImagePath != null)
                                        finger.IsoImage = FingerPrintWSQImagePath;
                                }

                                if (finger != null && !string.IsNullOrEmpty(finger.Bmp) || !string.IsNullOrEmpty(finger.Wsq))
                                {
                                    finger.RespondentHouseholdId = household.Id;
                                    household.RespondentFingerprints.Add(finger);
                                }
                            }
                        }

                        //Household Members
                        household.HouseholdMembers = new List<RegistrationMember>();
                        household.HouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString()).ToList();

                        if (household.HouseholdMembers != null && household.HouseholdMembers.Any())
                        {
                            foreach (var member in household.HouseholdMembers)
                            {

                                if (!string.IsNullOrEmpty(household.IdentificationPhoto))
                                {
                                    var idPhoto = ReadFile(member.IdentificationPhoto);
                                    if (idPhoto != null)
                                        member.IdentificationImage = idPhoto;
                                }

                                if (!string.IsNullOrEmpty(member.PassportPhoto))
                                {
                                    var passport = ReadFile(member.PassportPhoto);
                                    if (passport != null)
                                        member.PassportImage = passport;
                                }



                                //Member Disabilities
                                member.MemberDisabilities = new List<RegistrationMemberDisability>();
                                member.MemberDisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", member.Id.ToString()).ToList();

                                //Member Fingerprints
                                member.HouseholdMemberFingerPrints = new List<HouseholdMemberFingerPrint>();
                                member.HouseholdMemberFingerPrints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString()).ToList();


                                //Household Member Fingers
                                var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());
                                if (memberfingerprints != null && memberfingerprints.Any())
                                {
                                    foreach (var finger in memberfingerprints)
                                    {
                                        if (!string.IsNullOrEmpty(finger.Bmp))
                                        {
                                            var FingerPrintJPEGImagePath = ReadFile(finger.Bmp);
                                            if (FingerPrintJPEGImagePath != null)
                                                finger.BmpImage = FingerPrintJPEGImagePath;
                                        }

                                        if (!string.IsNullOrEmpty(finger.Wsq))
                                        {
                                            var FingerPrintTemplatePath = ReadFile(finger.Wsq);
                                            if (FingerPrintTemplatePath != null)
                                                finger.WsqImage = FingerPrintTemplatePath;
                                        }

                                        if (!string.IsNullOrEmpty(finger.Iso))
                                        {

                                            var FingerPrintWSQImagePath = ReadFile(finger.Iso);
                                            if (FingerPrintWSQImagePath != null)
                                                finger.IsoImage = FingerPrintWSQImagePath;
                                        }

                                        if (finger != null && !string.IsNullOrEmpty(finger.Bmp) || !string.IsNullOrEmpty(finger.Wsq))
                                        {
                                            finger.HouseholdMemberId = member.Id;
                                            member.HouseholdMemberFingerPrints.Add(finger);
                                        }
                                    }
                                }

                                member.HouseholdMemberMissingFingerPrints = new List<HouseholdMemberMissingFingerPrint>();
                                //Household Member Missing Fingers
                                var membermissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", member.Id.ToString());
                                if (membermissingfingerprints != null && membermissingfingerprints.Count > 0)
                                {
                                    foreach (var missingfinger in membermissingfingerprints)
                                    {
                                        missingfinger.HouseholdMemberId = member.Id;
                                        member.HouseholdMemberMissingFingerPrints.Add(missingfinger);
                                    }
                                }
                            }
                        }

                        //Household Characteristics
                        household.HouseholdCharacteristics = new HouseholdCharacteristics();
                        household.HouseholdCharacteristics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString()).FirstOrDefault();


                        //Household HouseholdService
                        household.HouseholdServices = new HouseholdService();
                        household.HouseholdServices = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString()).FirstOrDefault();

                        //Household HouseholdAssets
                        household.HouseholdAssets = new List<HouseholdAsset>();
                        var allassets = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString()).ToList();
                        if (allassets != null && allassets.Any())
                        {
                            foreach (var asset in allassets)
                            {
                                if (!string.IsNullOrEmpty(asset.AssetPhoto))
                                {
                                    var assetimage = ReadFile(asset.AssetPhoto);
                                    if (assetimage != null)
                                        asset.AssetPhotoBytes = assetimage;
                                }
                                household.HouseholdAssets.Add(asset);
                            }
                        }

                        //Household HouseholdIncomes
                        household.HouseholdIncomes = new List<HouseholdIncome>();
                        household.HouseholdIncomes = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString()).ToList();


                        //Household Approval Comments
                        household.HouseholdApprovalComments = new List<HouseholdApprovalEntry>();
                        household.HouseholdApprovalComments = App.Database.GetTableRows<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", household.Id.ToString()).ToList();


                        //Household Random Survey Responses
                        household.RandomSurveyResponses = new List<RandomSurveyResponse>();
                        household.RandomSurveyResponses = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString()).ToList();

                        //Household HouseholdFamilyTrees
                        household.HouseholdFamilyTrees = new List<HouseholdFamilyTree>();
                        household.HouseholdFamilyTrees = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", household.Id.ToString()).ToList();

                        //Reset Ids
                        household.Id = 0;
                        RejectedHouseholds.Add(household);
                    }
                }
                else
                {
                    return RejectedHouseholds;
                }
            }
            catch (Exception ex)
            {
                dataExchangeResponse.Error = "Sharing Declined - Error Processing the Household";
                dataExchangeResponse.ErrorDescription = "There was an error processing the househld information is missing. Please try again" + ex.Message;

                //Logs
                var log = new ErrorLogVm();
                log.Error = dataExchangeResponse.Error;
                log.EnumeratorId = Settings.EnumeratorId;
                log.ErrorDescription = dataExchangeResponse.ErrorDescription;
                await _errorLogService.AddLogErrorAsync(log);
                return RejectedHouseholds;
            }
            return RejectedHouseholds;
        }
        public async Task DeleteHouseholdRecord(Registration registration)
        {
            var household = App.Database.GetTableRows<Registration>("Registration", "UniqueId", registration.UniqueId).FirstOrDefault();
            if (household != null)
            {
                var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                if (householdAssetReg != null)
                {
                    foreach (var subItem2 in householdAssetReg)
                    {
                        await App.Database.DeleteAsync(subItem2);
                    }
                }

                var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                if (householdIncomeReg != null)
                {
                    foreach (var subItem3 in householdIncomeReg)
                    {
                        await App.Database.DeleteAsync(subItem3);
                    }
                }

                var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", household.Id.ToString());
                if (householdMonthsAwayReg != null)
                {
                    foreach (var subItem4 in householdMonthsAwayReg)
                    {
                        await App.Database.DeleteAsync(subItem4);
                    }
                }

                var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                if (householdService != null)
                {
                    foreach (var subItem5 in householdService)
                    {
                        await App.Database.DeleteAsync(subItem5);
                    }
                }

                var householdapprovals = App.Database.GetTableRows<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", household.Id.ToString());
                if (householdapprovals != null)
                {
                    foreach (var approval in householdapprovals)
                    {
                        await App.Database.DeleteAsync(approval);
                    }
                }


                var householdrandomquestions = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString());
                if (householdrandomquestions != null)
                {
                    foreach (var random in householdrandomquestions)
                    {
                        await App.Database.DeleteAsync(random);
                    }
                }

                var respondentfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString());
                if (respondentfingers != null)
                {
                    foreach (var finger in respondentfingers)
                    {
                        await App.Database.DeleteAsync(finger);
                    }
                }

                var respondentmissingfingers = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString());
                if (respondentmissingfingers != null)
                {
                    foreach (var finger in respondentmissingfingers)
                    {
                        await App.Database.DeleteAsync(finger);
                    }
                }


                var householdtree = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", household.Id.ToString());
                if (householdtree != null)
                {
                    foreach (var item8 in householdtree)
                    {
                        await App.Database.DeleteAsync(item8);
                    }
                }

                var householdresponses = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString());
                if (householdresponses != null)
                {
                    foreach (var item9 in householdresponses)
                    {
                        await App.Database.DeleteAsync(item9);
                    }
                }



                var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                if (householdMembers != null)
                {
                    foreach (var subItem6 in householdMembers)
                    {
                        await App.Database.DeleteAsync(subItem6);

                        var allfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", subItem6.Id.ToString());
                        if (allfingerprints != null)
                        {
                            foreach (var finger in allfingerprints)
                            {
                                await App.Database.DeleteAsync(finger);
                            }
                        }

                        var allmissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", subItem6.Id.ToString());
                        if (allmissingfingerprints != null)
                        {
                            foreach (var finger in allmissingfingerprints)
                            {
                                await App.Database.DeleteAsync(finger);
                            }
                        }
                    }
                }

                var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                if (householdXctics != null)
                {
                    foreach (var subItem7 in householdXctics)
                    {
                        await App.Database.DeleteAsync(subItem7);
                    }
                }


                await App.Database.DeleteAsync(household);
            }
        }

        public int DetectDuplicateHouseholdMembers(List<RegistrationMember> householdMembers)
        {
            var yesoption = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
            var nooption = App.Database.SystemCodeDetailGetByCode("BA", "No");

            int IsDuplicate = nooption.Id;

            if (householdMembers != null && householdMembers.Count == 0)
            {
                return IsDuplicate;
            }

            if (householdMembers != null && householdMembers.Any())
            {

                foreach (var member in householdMembers)
                {

                    var matchingByName = householdMembers
                        .Where(m => m.MemberUniqueId != member.MemberUniqueId &&
                                    m.MemberFullName.Trim() == member.MemberFullName.Trim()).ToList();

                    if (matchingByName.Any())
                        IsDuplicate = yesoption.Id;

                    var matchingByAllFields = householdMembers
                        .Where(m => m.MemberUniqueId != member.MemberUniqueId &&
                                    m.MemberFullName.Trim() == member.MemberFullName.Trim() &&
                                    m.DateOfBirth == member.DateOfBirth &&
                                    m.SexId == member.SexId &&
                                    (string.IsNullOrWhiteSpace(m.IdentityNumber) ? "" : m.IdentityNumber) == (string.IsNullOrWhiteSpace(member.IdentityNumber) ? "" : member.IdentityNumber) &&
                                    (string.IsNullOrWhiteSpace(m.PhoneNumber) ? "" : m.PhoneNumber) == (string.IsNullOrWhiteSpace(member.PhoneNumber) ? "" : member.PhoneNumber))

                        .ToList();

                    if (matchingByAllFields.Any())
                        IsDuplicate = yesoption.Id;
                }
            }
            else
            {
                return IsDuplicate;
            }

            return IsDuplicate;
        }
        public static void ForceMemoryCleanup()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Java.Lang.JavaSystem.Gc();
            }
            catch { /* Swallow exceptions from GC calls */ }
        }

        private string? ToFullPhone(string? normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            var digits = new string(normalized.Where(char.IsDigit).ToArray());

            // If it's already 12 digits (e.g., 252xxxxxxxxx), return as is
            if (digits.Length == 12 && digits.StartsWith("252"))
                return digits;

            // If it's 9 digits (e.g., 6xxxxxxxx), prefix with 252
            if (digits.Length == 9)
                return $"252{digits}";

            // Otherwise, return as is (invalid or unexpected length)
            return digits;
        }

    }
}
