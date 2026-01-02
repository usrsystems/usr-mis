using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Models;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Interface
{
    public interface IMobileAppVersionService
    {
        Task<AppVersionResponse> DownloadAndInstallApk(string version);

        Task<AppVersionResponse> InstallApk(string apkFilePath);

        Task<bool> IsPackageInstalled(string packageName);
    }
}
