using Acr.UserDialogs;
using Android.Content;
using Android.Content.PM;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Database;
using QA.Mobile.ViewModels;
namespace QA.Mobile.Services
{
    public class MobileAppVersionService : LocalBaseViewModel
    {
        public MobileAppVersionService() { }

        public async Task<AppVersionResponse> DownloadAndInstallApk(string version)
        {
            AppVersionResponse apiresponse = new();

            try
            {
                var apkUrl = $"{Constants.BaseMisLink}/uploads/mobile/somalia.usr.thirdparty-{version}.apk";
                var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };

                IsBusy = true;

                var response = await client.GetAsync(apkUrl, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    apiresponse.Status = false;
                    apiresponse.Error = "Download failed";
                    apiresponse.ErrorDescription = "Unable to download APK from server.";
                    IsBusy = false;
                    return apiresponse;
                }

                // Save APK to app-specific external storage
                var fileName = $"somalia.usr.thirdparty_{DateTime.UtcNow:yyMMddHHmmssfff}.apk";
                var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                var externalStoragePath = context.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads)?.AbsolutePath;
                var localFilePath = Path.Combine(externalStoragePath!, fileName);


                await using (var responseStream = await response.Content.ReadAsStreamAsync())
                await using (var fileStream = new FileStream(localFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                using (var progress = UserDialogs.Instance.Progress("Please wait..."))
                {
                    progress.PercentComplete = 0;

                    var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                    var canReportProgress = totalBytes > 0;
                    long totalRead = 0;
                    var buffer = new byte[8192];
                    int bytesRead;

                    while ((bytesRead = await responseStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                        totalRead += bytesRead;

                        if (canReportProgress)
                        {
                            var percent = (int)((double)totalRead / totalBytes * 100);
                            progress.PercentComplete = percent;
                            progress.Title = $"Downloading and updating... {percent}%";
                        }
                    }
                }

                //var apkBytes = await response.Content.ReadAsByteArrayAsync();
                //await File.WriteAllBytesAsync(localFilePath, apkBytes);

                //if (File.Exists(localFilePath))
                //    File.Delete(localFilePath);

                //await using (var fileStream = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
                //{
                //    await response.Content.CopyToAsync(fileStream);
                //}

                // Proceed with installation
                apiresponse = await InstallApk(localFilePath);
            }
            catch (Exception ex)
            {
                apiresponse.Status = false;
                apiresponse.Error = "Download error";
                apiresponse.ErrorDescription = $"Error downloading APK: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }

            return apiresponse;
        }

        private async Task<AppVersionResponse> InstallApk(string apkFilePath)
        {
            AppVersionResponse apiresponse = new();

            try
            {
                var context = Platform.CurrentActivity ?? Android.App.Application.Context;

                var apkFile = new Java.IO.File(apkFilePath);
                if (!apkFile.Exists())
                {
                    apiresponse.Status = false;
                    apiresponse.Error = "File missing";
                    apiresponse.ErrorDescription = "APK file was not found after download.";
                    return apiresponse;
                }

                var apkInfo = GetPackageNameFromApk(apkFilePath);
                var currentVersion = AppInfo.Version.ToString();

                if (apkInfo != null && apkInfo.VersionName == currentVersion)
                {
                    apiresponse.Status = false;
                    apiresponse.Error = "Already installed";
                    apiresponse.ErrorDescription = "The app is already on the latest version.";
                    return apiresponse;
                }

                // Build install intent
                var apkUri = AndroidX.Core.Content.FileProvider.GetUriForFile(
                    context,
                    $"{context.PackageName}.fileprovider", // must match manifest provider
                    apkFile);

                var installIntent = new Intent(Intent.ActionView)
                    .SetDataAndType(apkUri, "application/vnd.android.package-archive")
                    .AddFlags(ActivityFlags.GrantReadUriPermission | ActivityFlags.NewTask);

                await Task.Run(() => context.StartActivity(installIntent));

                apiresponse.Status = true;
            }
            catch (Exception ex)
            {
                apiresponse.Status = false;
                apiresponse.Error = "Install error";
                apiresponse.ErrorDescription = $"Failed to install APK: {ex.Message}";
            }

            return apiresponse;
        }

        public PackageInfo? GetPackageNameFromApk(string apkFilePath)
        {
            try
            {
                var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                var pm = context.PackageManager;
                return pm?.GetPackageArchiveInfo(apkFilePath, PackageInfoFlags.MatchAll);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error parsing APK: " + ex.Message);
                return null;
            }
        }
        private double _downloadProgress;
        public double DownloadProgress
        {
            get => _downloadProgress;
            set => SetProperty(ref _downloadProgress, value); 
        }

        public bool IsPackageInstalled(string packageName)
        {
            try
            {
                var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                context.PackageManager!.GetApplicationInfo(packageName, 0);
                return true; // Package found
            }
            catch (PackageManager.NameNotFoundException)
            {
                return false; // Package not found
            }
        }

    }
}
