using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Models;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Interface
{
    public interface IMobileAppVersionService
    {
        Task<AppVersionResponse> DownloadAndInstallApk(string version);

        Task<AppVersionResponse> InstallApk(string apkFilePath);

        Task<bool> IsPackageInstalled(string packageName);
    }
}
