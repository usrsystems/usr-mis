using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.Database;
using Android.Database.Sqlite;
using Android.OS;
using Android.Util;
using Mcv.Facepass;
using Mcv.Facepass.Types;
using Microsoft.Maui;
using Environment = Android.OS.Environment;

namespace FacePassAndroid;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    public class UserModel
    {
        public long Id { get; set; }
        public string Name { get; set; }  
        public string FaceToken { get; set; }
        public string GroupName { get; set; }
    }
    
    public static MainActivity Instance { get; private set; }
    public static FacePassHandler FaceHandler { get; private set; }
    public const int ENROLL_REQUEST_CODE = 200;

    private SQLiteDatabase _db;
    const string GROUP_NAME = "default-group";
    
    
    
    protected override void OnCreate(Bundle savedInstanceState)
    {
        Instance = this;
        base.OnCreate(savedInstanceState);

       InitDatabase();
        //_ = InitializeSdkAsync(useDualCamera: false);
    }
    
    void InitDatabase()
    {
        var helper = new DatabaseHelper(this);
        _db = helper.WritableDatabase;
        Log.Info("FacePass", "✅ SQLite database initialized.");
    }

    public Task<bool> InitializeSdkAsync(bool useDualCamera = false)
    {
        return Task.Run<bool>(async () =>
        {
            Log.Debug("FacePass", "1️⃣ InitSDK → start");
            FacePassHandler.InitSDK(ApplicationContext);
            Log.Debug("FacePass", "1️⃣ InitSDK → done");

            // ── 2️⃣ Wait for hardware auth ──────────────────────────────
            Log.Debug("FacePass", "2️⃣ Waiting for hardware authorization…");
            while (!FacePassHandler.IsAuthorized)
            {
                Log.Debug("FacePass", $"   ⏳ IsAuthorized={FacePassHandler.IsAuthorized}");
                await Task.Delay(300);
            }
            Log.Debug("FacePass", "2️⃣ Authorized");
            
            // ── 3️⃣ Wait for SDK readiness ──────────────────────────────
            Log.Debug("FacePass", "3️⃣ Waiting for SDK availability…");
            while (!FacePassHandler.IsAvailable)
            {
                Log.Debug("FacePass", $"   ⏳ IsAvailable={FacePassHandler.IsAvailable}");
                await Task.Delay(300);
            }
            Log.Debug("FacePass", "3️⃣ SDK is available");
            
            // ── 4️⃣ Create on-device folder ─────────────────────────────
            var baseDir = GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads)?.AbsolutePath
                          ?? GetExternalFilesDir(null)?.AbsolutePath
                          ?? FilesDir.AbsolutePath; // final internal fallbac
            var sdkPath = System.IO.Path.Combine(baseDir, "facepass");
            System.IO.Directory.CreateDirectory(sdkPath);
            Log.Debug("FacePass", $"4️⃣ Creating SDK directory at: {sdkPath}");
            Directory.CreateDirectory(sdkPath);
            Log.Debug("FacePass", $"   ✅ Directory exists: {Directory.Exists(sdkPath)}");
            
            // ── 5️⃣ Inspect & log Assets/Models ────────────────────────
            AssetManager assets = Assets;
            var modelFiles = assets.List("Models");
            Log.Debug("FacePass", $"5️⃣ Found {modelFiles.Length} model(s) in Assets/Models:");
            foreach (var f in modelFiles)
                Log.Debug("FacePass", $"   • {f}");
            
            // ── 6️⃣ Build FacePassConfig & load every model ─────────────
            var config = new FacePassConfig();
            
            FacePassModel LoadModel(string label, string assetPath)
            {
                Log.Debug("FacePass", $"6️⃣ Loading {label} from {assetPath}");
                // Use the two-parameter overload:
                var m = FacePassModel.InitModel(assets, assetPath);
                Log.Debug("FacePass", $"   → {label} loaded? {(m != null)}");
                return m;
            }
            
            config.PoseBlurModel = LoadModel("PoseBlurModel", "Models/attr.pose_blur.arm.190630.bin");
            config.LivenessModel = LoadModel("LivenessModel", "Models/liveness.CPU.rgb.G.bin");
            config.SearchModel = LoadModel("SearchModel", "Models/feat2.arm.K.v1.0_1core.bin");
            config.DetectModel = LoadModel("DetectModel", "Models/detector.arm.G.bin");
            config.DetectRectModel = LoadModel("DetectRectModel", "Models/detector_rect.arm.G.bin");
            config.LandmarkModel = LoadModel("LandmarkModel", "Models/pf.lmk.arm.E.bin");
            config.RcAttributeModel = LoadModel("RcAttributeModel", "Models/attr.RC.arm.G.bin");
            config.OcclusionFilterModel = LoadModel("OcclusionFilterModel", "Models/attr.occlusion.arm.20201209.bin");
            
            // ── 7️⃣ Apply thresholds & flags ────────────────────────────
            Log.Debug("FacePass", "7️⃣ Applying thresholds & flags");
            config.RcAttributeAndOcclusionMode = 1;
            config.SearchThreshold = 65f;
            config.LivenessThreshold = 80f;
            config.LivenessGaThreshold = 85f;

            config.LivenessEnabled = true;
            config.RgbIrLivenessEnabled = false;

            config.PoseThreshold = new FacePassPose(30f, 30f, 30f);
            config.BlurThreshold = 0.8f;
            config.LowBrightnessThreshold = 70f;
            config.HighBrightnessThreshold = 210f;
            config.BrightnessSTDThreshold = 80f;
            config.FaceMinThreshold = 100;
            config.RetryCount = 2;
            config.SmileEnabled = false;
            config.MaxFaceEnabled = true;
            config.FileRootPath = sdkPath;

            Log.Debug("FacePass", $"   → Search={config.SearchThreshold}, Liveness={config.LivenessThreshold}");

            // ── 8️⃣ Instantiate FacePassHandler ─────────────────────────
            try
            {
                Log.Debug("FacePass", "8️⃣ Instantiating FacePassHandler");
                FaceHandler = new FacePassHandler(config);
                Log.Info("FacePass", "✅ FacePassHandler initialized");
            }
            catch (Exception ex)
            {
                Log.Error("FacePass", $"❌ Constructor failed: {ex}");
                return false;
            }
            
            // ── 9️⃣ Tweak AddFaceConfig (optional) ──────────────────────
            Log.Debug("FacePass", "9️⃣ Tweaking AddFaceConfig");
            var addCfg = FaceHandler.AddFaceConfig;
            addCfg.PoseThreshold = new FacePassPose(30f, 30f, 30f);
            addCfg.BlurThreshold = 0.7f;
            addCfg.LowBrightnessThreshold = 70f;
            addCfg.HighBrightnessThreshold = 210f;
            addCfg.BrightnessSTDThresholdLow = 14.14f;
            addCfg.BrightnessSTDThreshold = 63.25f;
            addCfg.FaceMinThreshold = 100;
            addCfg.RcAttributeAndOcclusionMode = 2;
            FaceHandler.SetAddFaceConfig(addCfg);
            Log.Info("FacePass", "🔧 AddFaceConfig applied");

            Log.Info("FacePass", "🎉 SDK initialization complete!");
            
            // ── 8.1️⃣ Ensure a local group is ready ──────────────────────
            try
            {
                var local = FaceHandler.GetLocalGroups() ?? new string[0];
                if (!local.Contains(GROUP_NAME))
                {
                    Log.Debug("FacePass", $"8.1️⃣ Creating local group “{GROUP_NAME}”");
                    FaceHandler.CreateLocalGroup(GROUP_NAME);
                }
                // Load group into memory as required by SDK before recognize/bind
                FaceHandler.InitLocalGroup(GROUP_NAME);
                Log.Info("FacePass", $"   → Using group “{GROUP_NAME}”");
            }
            catch (Exception ex)
            {
                Log.Error("FacePass", $"❌ Could not prepare group: {ex}");
                return false;
            }
            return true;
        });
    }
    
    public List<UserModel> GetRegisteredUsers()
    {
        var helper = new DatabaseHelper(this);
        var users = helper.GetAllUsers();
        return users.Select(u => new UserModel 
        { 
            Id = u.Id,
            Name = u.Name,          
            FaceToken = u.FaceToken, 
            GroupName = u.GroupName 
        }).ToList();
    }
    
    public void LaunchEnrollFlow(string userName, string groupName)
    {
        //var intent = new Intent(this, typeof(ScanFaceActivity));
        //intent.PutExtra("UserName", userName);
        //intent.PutExtra("GroupName", groupName);
        //StartActivityForResult(intent, ENROLL_REQUEST_CODE);
    }
    
    protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
    {
        base.OnActivityResult(requestCode, resultCode, data);

        if (requestCode == ENROLL_REQUEST_CODE)
        {
            if (resultCode == Result.Ok)
            {
                // Enrollment succeeded
                ReloadUserList();
            }
            else
            {
                // Enrollment cancelled or failed
                Log.Warn("FacePass", "Enrollment flow did not complete successfully.");
            }
        }
    }
    
    void ReloadUserList()
    {
        // TODO: re-query your DB (GetRegisteredUsers) and update your UI,
        // e.g. notify an adapter or set BindingContext on your FaceManagerPage.
        var users = GetRegisteredUsers();
        // … update your page …
    }

}