using Android.Content;
using Android.Hardware;
using Android.Util;
using Android.Views;
using Android.Widget;
using AG = Android.Graphics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Mcv.Facepass.Types;
using System.Threading;
using Android.OS;
using Java.Lang;
using System.Linq;
using System.Threading.Tasks;
using AndroidX.AppCompat.App;
using Microsoft.Maui.Controls;
using Exception = System.Exception;
using Thread = System.Threading.Thread;
using SurfaceTexture = Android.Graphics.SurfaceTexture;
using System.Text;

namespace FacePassAndroid;

public enum FaceDetectionMode
{
    Recognition,
    Enrollment
}

// RecognizeData (Java parity)
public class RecognizeData
{
    public byte[] Message { get; set; }
    public FacePassTrackOptions[] TrackOpt { get; set; }

    public RecognizeData(byte[] message)
    {
        Message = message;
        TrackOpt = null;
    }

    public RecognizeData(byte[] message, FacePassTrackOptions[] opt)
    {
        Message = message;
        TrackOpt = opt;
    }
}

// CameraFrameData (Java parity)
public class CameraFrameData
{
    public byte[] Nv21Data { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int Rotation { get; set; }
    public bool Mirror { get; set; }

    public CameraFrameData(byte[] nv21Data, int width, int height, int rotation, bool mirror)
    {
        Nv21Data = nv21Data;
        Width = width;
        Height = height;
        Rotation = rotation;
        Mirror = mirror;
    }
}

public class CameraPreviewView : FrameLayout, Camera.IPreviewCallback
{
    private const string GROUP_NAME = "default-group";

    private TextureView _textureView;
    private Camera _camera;
    private FaceBoxOverlayView _faceOverlay;
    private TextView _statusText;

    // FP08 parity
    private readonly bool _cameraFront = true;
    private readonly int _cameraRotation = 90; // FacePassImage rotation for FP08
    private readonly bool _mirror = true; // FRONT preview is mirrored on screen

    // Threads
    private HandlerThread _feedFrameThread;
    private Handler _feedFrameHandler;
    private HandlerThread _recognizeThread;
    private Handler _recognizeHandler;
    private Handler _mainHandler;

    // Queues
    private readonly BlockingCollection<RecognizeData> _recognizeDataQueue = new(5);
    private readonly BlockingCollection<CameraFrameData> _feedFrameQueue = new(1);


    // DB + UI
    private DatabaseHelper _dbHelper;
    private AndroidX.AppCompat.App.AlertDialog _progressDialog;

    // State
    public FaceDetectionMode CurrentMode = FaceDetectionMode.Recognition;
    private volatile bool _ignoreThreadWhile = false;
    private volatile bool _isDestroyed = false;
    private volatile bool _isEnrollmentDialogShowing = false;
    private volatile bool _enrolling = false;

    // Enrollment source (NV21)
    private readonly object _enrollLock = new();
    private CameraFrameData _lastFrameForEnroll; // deep-copied NV21 + meta

    public event Action OnNavigateAway;

    public CameraPreviewView(Context ctx) : base(ctx)
    {
        _textureView = new TextureView(ctx)
        {
            LayoutParameters = new LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent)
        };
        _faceOverlay = new FaceBoxOverlayView(ctx)
        {
            LayoutParameters = new LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent)
        };
        _statusText = new TextView(ctx)
        {
            LayoutParameters = new LayoutParams(LayoutParams.MatchParent, LayoutParams.WrapContent),
            Text = "Searching for face...",
            TextSize = 16,
            Gravity = GravityFlags.Center
        };
        _statusText.SetTextColor(AG.Color.White);
        _statusText.SetBackgroundColor(AG.Color.Argb(128, 0, 0, 0));
        _statusText.SetPadding(20, 20, 20, 20);

        AddView(_textureView);
        AddView(_faceOverlay);
        AddView(_statusText);

        _textureView.SurfaceTextureListener = new TextureSurfaceListener(this);
        _mainHandler = new Handler(Looper.MainLooper);
        _dbHelper = new DatabaseHelper(ctx);

        StartRecognizeThread();
        StartFeedFrameThread();

        Log.Debug("FacePass", "🔧 FP08 init: FacePassImage rotation=90, preview mirror=true; display orientation=90");
    }

    private class TextureSurfaceListener : Java.Lang.Object, TextureView.ISurfaceTextureListener
    {
        private readonly CameraPreviewView _p;

        public TextureSurfaceListener(CameraPreviewView p)
        {
            _p = p;
        }

        public void OnSurfaceTextureAvailable(SurfaceTexture surface, int width, int height) => _p.OpenCamera();

        public void OnSurfaceTextureSizeChanged(SurfaceTexture surface, int width, int height)
        {
        }

        public bool OnSurfaceTextureDestroyed(SurfaceTexture surface)
        {
            _p.CloseCamera();
            return true;
        }

        public void OnSurfaceTextureUpdated(SurfaceTexture surface)
        {
        }
    }

    // Threads
    private void StartFeedFrameThread()
    {
        if (_feedFrameThread != null) return;
        _feedFrameThread = new HandlerThread("FeedFrame");
        _feedFrameThread.Start();
        _feedFrameHandler = new Handler(_feedFrameThread.Looper);
        _feedFrameHandler.Post(FeedFrameLoop);
        Log.Debug("FacePass", "🎬 FeedFrameThread started");
    }

    private void StartRecognizeThread()
    {
        if (_recognizeThread != null) return;
        _recognizeThread = new HandlerThread("Recognize");
        _recognizeThread.Start();
        _recognizeHandler = new Handler(_recognizeThread.Looper);
        _recognizeHandler.Post(RecognizeLoop);
        Log.Debug("FacePass", "🔍 RecognizeThread started");
    }

    // Feed loop
    private void FeedFrameLoop()
    {
        Log.Debug("FacePass", "🔄 FeedFrameLoop started");

        while (!_isDestroyed && _feedFrameThread?.IsAlive == true)
        {
            if (_ignoreThreadWhile)
            {
                Thread.Sleep(100);
                continue;
            }

            if (MainActivity.FaceHandler == null)
            {
                Thread.Sleep(100);
                continue;
            }

            try
            {
                CameraFrameData frame;
                if (!_feedFrameQueue.TryTake(out frame, 100)) continue;

                // Build FacePassImage exactly like Java feed
                var fpImage = new FacePassImage(frame.Nv21Data, frame.Width, frame.Height, _cameraRotation,
                    FacePassImageType.Nv21);


                Log.Debug("FacePass",
                    $"📩 feed NV21: {frame.Width}x{frame.Height} rot={_cameraRotation} mirror={_mirror}");

                // Detect
                var detectionResult = MainActivity.FaceHandler.FeedFrame(fpImage);

                // Overlay
                // Overlay + cache only when we have faces
                if (detectionResult == null || detectionResult.FaceList?.Count == 0)
                {
                    _mainHandler.Post(() =>
                    {
                        _faceOverlay.Clear();
                        _faceOverlay.UpdateOverlay();
                    });
                }
                else
                {
                    var faces = detectionResult.FaceList.ToArray();

                    // ✅ cache only “good” frames (same NV21 + rot/mirror as feed)
                    lock (_enrollLock)
                    {
                        _lastFrameForEnroll = new CameraFrameData(
                            (byte[])frame.Nv21Data.Clone(),
                            frame.Width,
                            frame.Height,
                            _cameraRotation,
                            _mirror
                        );
                    }

                    _mainHandler.Post(() => ShowFacePassFace(faces, frame));
                }

                // Recognition
                FacePassLivenessResult[] livenessResults;
                if (detectionResult != null && detectionResult.Message?.Count > 0)
                {
                    FacePassTrackOptions[] trackOpts = new FacePassTrackOptions[detectionResult.Images?.Count ?? 0];
                    if (detectionResult.Images != null)
                    {
                        for (int i = 0; i < detectionResult.Images.Count; ++i)
                        {
                            var img = detectionResult.Images[i];
                            if (img.RcAttr?.RespiratorType != FacePassRCAttribute.FacePassRespiratorType.Invalid &&
                                img.RcAttr?.RespiratorType != FacePassRCAttribute.FacePassRespiratorType.NoRespirator)
                            {
                                trackOpts[i] = new FacePassTrackOptions(img.TrackId, 60f, 80f, 85f, -1f);
                            }
                        }
                    }

                    byte[] msgBytes = detectionResult.Message is byte[] raw ? raw : detectionResult.Message.ToArray();

                    _recognizeDataQueue.TryAdd(new RecognizeData(msgBytes, trackOpts));
                }
                else
                {
                    Log.Debug("FacePass", "⚠️ no message");
                }
            }
            catch (Exception ex)
            {
                Log.Error("FacePass", $"💥 FeedFrame error: {ex.Message}");
            }
        }

        Log.Debug("FacePass", "🔄 FeedFrameLoop ended");
    }

    // Recognition worker
    private void RecognizeLoop()
{
    Log.Debug("FacePass", "🔍 RecognizeLoop started");

    while (!_isDestroyed && _recognizeThread?.IsAlive == true)
    {
        if (_ignoreThreadWhile)
        {
            Thread.Sleep(100);
            continue;
        }

        try
        {
            RecognizeData data;
            if (!_recognizeDataQueue.TryTake(out data, 100)) continue;

            Log.Debug("FacePass", "🔎 recognize begin");
            var results = MainActivity.FaceHandler.Recognize(GROUP_NAME, data.Message, 1, data.TrackOpt);
            Log.Debug("FacePass",
                $"🔎 Recognition returned: {(results == null ? "null" : results.Length + " result arrays")}");

            bool recognized = false;

            if (results != null && results.Length > 0)
            {
                foreach (var arr in results)
                {
                    if (arr == null || arr.Length == 0) continue;

                    foreach (var r in arr)
                    {
                        int liveCode = r.LivenessErrorCode; // 0 == live, non-zero == spoof/fake
                        var state = r.RecognitionState;

                        Log.Debug("FacePass",
                            $"🧪 Track={r.TrackId} Liveness={liveCode} RecogState={state}");

                        // 🚨 If spoof detected → stop immediately
                        if (liveCode != 0)
                        {
                            _mainHandler.Post(() =>
                            {
                                _faceOverlay.SetFaceDetectionState(FaceBoxOverlayView.FaceDetectionState.NotRecognized);
                                UpdateStatus("⛔ Spoof Detected - Fake Face");
                            });
                            // break out, do NOT process recognition/enrollment
                            goto EndOfFrame;
                        }

                        // Normal live recognition flow
                        if (state == FacePassRecognitionState.RecognitionPass)
                        {
                            var token = Encoding.GetEncoding("ISO-8859-1").GetString(r.FaceToken.ToArray());
                            Log.Debug("FacePass", $"✅ RECOGNIZED track={r.TrackId} token={token}");
                            recognized = true;

                            _mainHandler.Post(() =>
                                _faceOverlay.SetFaceDetectionState(FaceBoxOverlayView.FaceDetectionState.Recognized));

                            FindUserByFaceToken(token, r.TrackId);
                        }
                        else
                        {
                            _mainHandler.Post(() =>
                            {
                                _faceOverlay.SetFaceDetectionState(FaceBoxOverlayView.FaceDetectionState.NotRecognized);
                                if (!_enrolling && !_isEnrollmentDialogShowing)
                                {
                                    ShowEnrollmentConfirmationDialog();
                                }
                                else
                                {
                                    UpdateStatus("Unknown person detected");
                                }
                            });
                        }
                    }
                }
            }

            // If nothing was recognized at all
            if (!recognized && (results == null || results.Length == 0))
            {
                _mainHandler.Post(() =>
                {
                    _faceOverlay.SetFaceDetectionState(FaceBoxOverlayView.FaceDetectionState.NotRecognized);
                    if (!_enrolling && !_isEnrollmentDialogShowing)
                    {
                        ShowEnrollmentConfirmationDialog();
                    }
                    else
                    {
                        UpdateStatus("Unknown person detected");
                    }
                });
            }

        EndOfFrame: ; // 👈 ensures spoof skips further logic
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"💥 Recognition error: {ex.Message}");
        }
    }

    Log.Debug("FacePass", "🔍 RecognizeLoop ended");
}

    // === Enrollment: use the SAME NV21 + rotation as detection (Java parity) ===
    private void ShowEnrollmentConfirmationDialog()
    {
        if (_isDestroyed || Context == null || _isEnrollmentDialogShowing) return;
        var act = Context as AppCompatActivity;
        if (act == null) return;

        _isEnrollmentDialogShowing = true;

        new AndroidX.AppCompat.App.AlertDialog.Builder(act)
            .SetTitle("Register New User")
            .SetMessage("This person is not recognized. Would you like to register them?")
            .SetPositiveButton("Yes", (s, e) =>
            {
                Log.Debug("FacePass", "✅ enroll confirmed");
                ShowNameInputDialog();
            })
            .SetNegativeButton("No", (s, e) =>
            {
                _isEnrollmentDialogShowing = false;
                UpdateStatus("Registration cancelled");
            })
            .SetCancelable(false)
            .Create()
            .Show();
    }

    private void ShowNameInputDialog()
    {
        if (_isDestroyed || Context == null) return;
        var act = Context as AppCompatActivity;
        if (act == null) return;

        var input = new EditText(act) { Hint = "Enter person's name", InputType = Android.Text.InputTypes.ClassText };

        new AndroidX.AppCompat.App.AlertDialog.Builder(act)
            .SetTitle("Register New User")
            .SetMessage("Please enter the person's name:")
            .SetView(input)
            .SetPositiveButton("Register", (s, e) =>
            {
                var name = input.Text?.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    _isEnrollmentDialogShowing = false;
                    UpdateStatus("Name cannot be empty");
                    return;
                }

                ProcessEnrollment(name);
            })
            .SetNegativeButton("Cancel", (s, e) =>
            {
                _isEnrollmentDialogShowing = false;
                UpdateStatus("Registration cancelled");
            })
            .SetCancelable(false)
            .Create()
            .Show();

        input.RequestFocus();
    }

    private void ProcessEnrollment(string name)
    {
        if (_enrolling)
        {
            Log.Debug("FacePass", "⏳ enrollment busy");
            return;
        }

        _enrolling = true;
        Log.Debug("FacePass", $"🚀 enroll start for={name}");

        // Pause preview so the cached frame is stable and we don't keep updating _lastFrameForEnroll
        CloseCamera();
        ShowProcessingDialog(name);

        Task.Run(() =>
        {
            try
            {
                // 1) Use the SAME cached NV21 frame + rotation as detection (no bitmap building, no mirror math)
                CameraFrameData src;
                lock (_enrollLock)
                {
                    src = _lastFrameForEnroll;
                }

                if (src?.Nv21Data == null || src.Nv21Data.Length == 0)
                {
                    Log.Debug("FacePass", "❌ no cached NV21 for enrollment");
                    ShowResult("Failed to capture image", false);
                    return;
                }

                Log.Debug("FacePass",
                    $"👤 enroll NV21 bytes={src.Nv21Data.Length} size={src.Width}x{src.Height} rot={src.Rotation} mirror={src.Mirror}");

                // 2) Build FacePassImage with the SAME rotation used for feedFrame (e.g., 90 on FP08)
                //    Do NOT mirror/rotate manually here. Mirror is preview-only.
                var fp = new FacePassImage(src.Nv21Data, src.Width, src.Height, src.Rotation, FacePassImageType.Nv21);
                
                
                // 3) SDK-recommended path: addFaceDetect -> returns a registration-suitable image when quality passes
                var det = MainActivity.FaceHandler.AddFaceDetect(fp);
                if (det == null)
                {
                    Log.Debug("FacePass", "addFaceDetect returned null");
                    ShowResult("Enrollment failed: addFaceDetect returned null", false);
                    return;
                }

                int faceCount = det.FaceList != null ? det.FaceList.Count : 0;
                bool hasImg = det.Image != null;
                Log.Debug("FacePass", $"addFaceDetect: faces={faceCount} hasImage={hasImg}");
                var img = det.Image;
                Log.Debug("FacePass",
                    $"enroll image: type={img.FacePassImageType} rot={img.FacePassImageRotation} {img.Width}x{img.Height}");

                // If no registration image is returned, the frame didn't pass quality gates (pose/blur/brightness/minFace)
                if (det.Image == null)
                {
                    ShowResult("Enrollment failed: face did not pass registration quality checks", false);
                    return;
                }

                // 4) Register using the returned image (already aligned per SDK)
                FacePassAddFaceResult add = null;

                try
                {
                    // Ensure the addFace thresholds are active (SDK recommends setting before storage)
                    MainActivity.FaceHandler.SetAddFaceConfig(MainActivity.FaceHandler.AddFaceConfig);
                }
                catch (Exception ex)
                {
                    Log.Error("FacePass", $"SetAddFaceConfig error: {ex}");
                }

                try
                {
                    add = MainActivity.FaceHandler.AddFace(img);
                    Log.Debug("FacePass", $"addFace(image) -> {(add == null ? "null" : add.Result.ToString())}");
                }
                catch (Java.Lang.Throwable t)
                {
                    Log.Error("FacePass", $"addFace(image) threw: {t}");
                }

                // Fallback: try Bitmap path if image path failed (uses same NV21+rotation; we build an upright ARGB_8888)
                if (add == null)
                {
                    var upright = MakeUprightBitmapForEnroll(src); // already rotated upright
                    if (upright != null)
                    {
                        try
                        {
                            // Bitmap already upright; rotation=0
                            add = MainActivity.FaceHandler.AddFace(upright, 0);
                            Log.Debug("FacePass",
                                $"addFace(bitmap) -> {(add == null ? "null" : add.Result.ToString())}");
                        }
                        catch (Java.Lang.Throwable t)
                        {
                            Log.Error("FacePass", $"addFace(bitmap) threw: {t}");
                        }
                        finally
                        {
                            try
                            {
                                upright.Recycle();
                                upright.Dispose();
                            }
                            catch
                            {
                            }
                        }
                    }
                }

                // Prevent premature collection of JNI wrappers during the calls
                System.GC.KeepAlive(fp);
                System.GC.KeepAlive(det);
                System.GC.KeepAlive(img);

                if (add == null)
                {
                    ShowResult("Enrollment failed: addFace returned null (image/bitmap)", false);
                    return;
                }

                Log.Debug("FacePass", $"addFace result={add.Result} (0=OK,1=NoFace,>1=Quality)");
                if (add.Result != 0)
                {
                    var why = add.Result == 1 ? "no face detected in image" : $"quality/code {add.Result}";
                    ShowResult($"Enrollment failed: addFace {why}", false);
                    return;
                }

                // 5) Bind and persist
                var tok = add.FaceToken.ToArray();
                if (!BindAndPersist(name, tok)) return;

                ShowResult($"{name} enrolled successfully!", true);
            }
            catch (Exception ex)
            {
                Log.Error("FacePass", $"Enrollment error: {ex.Message}");
                ShowResult("Enrollment error", false);
            }
            finally
            {
                _enrolling = false;
            }
        });
    }

    // helper: bind & save
    private bool BindAndPersist(string name, byte[] tok)
    {
        var bound = MainActivity.FaceHandler.BindGroup(GROUP_NAME, tok);
        Log.Debug("FacePass", $"BindGroup={bound}");
        if (!bound)
        {
            ShowResult("Enrollment failed: BindGroup returned false", false);
            return false;
        }

        var tokenStr = Encoding.GetEncoding("ISO-8859-1").GetString(tok); // same encoding as Recognize()
        var id = _dbHelper.InsertUser(name, tokenStr, GROUP_NAME);
        Log.Debug("FacePass", $"DB insert id={id}");
        if (id <= 0)
        {
            ShowResult("Enrollment failed: DB insert error", false);
            return false;
        }

        return true;
    }

    // NV21 -> ARGB_8888 bitmap
    private AG.Bitmap Nv21ToBitmap(byte[] nv21, int w, int h)
    {
        try
        {
            var yuv = new AG.YuvImage(nv21, AG.ImageFormatType.Nv21, w, h, null);
            using var ms = new System.IO.MemoryStream();
            yuv.CompressToJpeg(new AG.Rect(0, 0, w, h), 100, ms);
            var bytes = ms.ToArray();
            var opts = new AG.BitmapFactory.Options { InPreferredConfig = AG.Bitmap.Config.Argb8888 };
            return AG.BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length, opts);
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"NV21->Bitmap error: {ex.Message}");
            return null;
        }
    }

    private AG.Bitmap MakeUprightBitmapForEnroll(CameraFrameData src)
    {
        var bmp = Nv21ToBitmap(src.Nv21Data, src.Width, src.Height);
        if (bmp == null) return null;
        using var m = new AG.Matrix();
        m.PostRotate(src.Rotation); // 90 on FP08
        var aligned = AG.Bitmap.CreateBitmap(bmp, 0, 0, bmp.Width, bmp.Height, m, true);
        if (!ReferenceEquals(aligned, bmp)) bmp.Recycle();
        return aligned;
    }

    private void ShowProcessingDialog(string name)
    {
        _mainHandler.Post(() =>
        {
            var act = Context as AppCompatActivity;
            if (act == null) return;
            _progressDialog = new AndroidX.AppCompat.App.AlertDialog.Builder(act)
                .SetMessage($"Registering {name}...")
                .SetCancelable(false)
                .Create();
            _progressDialog.Show();
        });
    }

    private void ShowResult(string message, bool success)
    {
        _mainHandler.Post(() =>
        {
            DismissProgressDialog();
            _isEnrollmentDialogShowing = false;
            if (success) ShowSuccessConfirmation(message);
            else UpdateStatus(message);
        });
    }

    private void ShowSuccessConfirmation(string message)
    {
        if (_isDestroyed || Context == null) return;
        var act = Context as AppCompatActivity;
        if (act == null) return;

        var dlg = new AndroidX.AppCompat.App.AlertDialog.Builder(act)
            .SetTitle("Registration Successful")
            .SetMessage(message)
            .SetPositiveButton("OK", (s, e) => _mainHandler.PostDelayed(() => OnNavigateAway?.Invoke(), 500))
            .SetCancelable(false)
            .Create();
        dlg.Show();

        _mainHandler.PostDelayed(() =>
        {
            if (dlg.IsShowing)
            {
                dlg.Dismiss();
                OnNavigateAway?.Invoke();
            }
        }, 3000);
    }

    // === Overlay mapping (exact FP08 Java mapping) ===
    private void ShowFacePassFace(FacePassFace[] detectResult, CameraFrameData frameData)
    {
        _faceOverlay.Clear();

        int w = _textureView.Width;
        int h = _textureView.Height;

        int cameraWidth = frameData.Width; // 640
        int cameraHeight = frameData.Height; // 480
        bool mirror = frameData.Mirror; // <-- use the runtime value (front cam == true)

        foreach (var face in detectResult)
        {
            float left = 0, top = 0, right = 0, bottom = 0;
            var m = new AG.Matrix();

            switch (frameData.Rotation) // 0/90/180/270
            {
                case 90:
                    m.SetScale(mirror ? -1 : 1, 1);
                    m.PostTranslate(mirror ? (float)cameraHeight : 0f, 0f);
                    m.PostScale((float)w / cameraHeight, (float)h / cameraWidth);

                    left = face.Rect.Top;
                    top = cameraWidth - face.Rect.Right;
                    right = face.Rect.Bottom;
                    bottom = cameraWidth - face.Rect.Left;
                    break;

                case 0:
                    m.SetScale(mirror ? -1 : 1, 1);
                    m.PostTranslate(mirror ? (float)cameraWidth : 0f, 0f);
                    m.PostScale((float)w / cameraWidth, (float)h / cameraHeight);

                    left = face.Rect.Left;
                    top = face.Rect.Top;
                    right = face.Rect.Right;
                    bottom = face.Rect.Bottom;
                    break;

                case 180:
                    m.SetScale(1, mirror ? -1 : 1);
                    m.PostTranslate(0f, mirror ? (float)cameraHeight : 0f);
                    m.PostScale((float)w / cameraWidth, (float)h / cameraHeight);

                    left = face.Rect.Right;
                    top = face.Rect.Bottom;
                    right = face.Rect.Left;
                    bottom = face.Rect.Top;
                    break;

                case 270:
                    m.SetScale(mirror ? -1 : 1, 1);
                    m.PostTranslate(mirror ? (float)cameraHeight : 0f, 0f);
                    m.PostScale((float)w / cameraHeight, (float)h / cameraWidth);

                    left = cameraHeight - face.Rect.Bottom;
                    top = face.Rect.Left;
                    right = cameraHeight - face.Rect.Top;
                    bottom = face.Rect.Right;
                    break;
            }

            var srect = new AG.RectF(left, top, right, bottom);
            var drect = new AG.RectF();
            m.MapRect(drect, srect);
            _faceOverlay.AddRect(drect, FaceBoxOverlayView.FaceDetectionState.Detecting);
        }

        _faceOverlay.UpdateOverlay(); // make sure this invalidates
    }

    // DB lookup + greet
    private void FindUserByFaceToken(string faceToken, long trackId)
    {
        if (string.IsNullOrEmpty(faceToken)) return;

        _mainHandler.Post(() =>
        {
            var user = _dbHelper.GetUserByFaceToken(faceToken);
            if (user != null)
            {
                try
                {
                    ShowFaceSignWindowAndRecord(user, "face", trackId);
                }
                catch (Exception ex)
                {
                    Log.Error("FacePass", $"ShowFaceSignWindow error: {ex.Message}");
                }
            }
            else UpdateStatus($"{GROUP_NAME} user not found in database");
        });
    }

    private void ShowFaceSignWindowAndRecord(UserInfo user, string type, long trackId)
    {
        if (_isDestroyed || (_progressDialog != null && _progressDialog.IsShowing)) return;

        ShowProgressDialog($"Hello {user.Name}!");

        _mainHandler.PostDelayed(() =>
        {
            DismissProgressDialog();
            _faceOverlay.SetFaceDetectionState(FaceBoxOverlayView.FaceDetectionState.Normal);

            _mainHandler.PostDelayed(() =>
            {
                if (MainActivity.FaceHandler != null)
                {
                    try
                    {
                        MainActivity.FaceHandler.SetMessage(trackId, 0);
                    }
                    catch (Exception ex)
                    {
                        Log.Error("FacePass", $"SetMessage error: {ex.Message}");
                    }
                }
            }, 2000);
        }, 3000);
    }

    // Camera open/setup/preview
    private void OpenCamera()
    {
        if (_isDestroyed) return;

        try
        {
            int cameraId = _cameraFront ? (int)CameraFacing.Front : (int)CameraFacing.Back;
            try
            {
                _camera = Camera.Open(cameraId);
            }
            catch (Exception)
            {
                if (Camera.NumberOfCameras > 0) _camera = Camera.Open(0);
                else _camera = null;
            }

            if (_camera != null)
            {
                SetupCamera();
                StartPreview();
            }
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"Camera open error: {ex.Message}");
        }
    }

    private void SetupCamera()
    {
        var p = _camera.GetParameters();
        _camera.SetDisplayOrientation(90);
        p.PreviewFormat = AG.ImageFormatType.Nv21;

        var sizes = p.SupportedPreviewSizes;
        Camera.Size best = sizes.FirstOrDefault(s => s.Width == 640 && s.Height == 480);
        if (best == null) best = sizes.OrderByDescending(s => s.Width * s.Height).FirstOrDefault();
        if (best != null)
        {
            p.SetPreviewSize(best.Width, best.Height);
            Log.Debug("FacePass", $"📐 preview={best.Width}x{best.Height}");
        }

        _camera.SetParameters(p);
    }

    private void StartPreview()
    {
        if (_camera == null || _textureView?.SurfaceTexture == null) return;
        try
        {
            _camera.SetPreviewTexture(_textureView.SurfaceTexture);
            _camera.SetPreviewCallback(this);
            _camera.StartPreview();
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"Preview start error: {ex.Message}");
        }
    }

    private void CloseCamera()
    {
        if (_camera == null) return;
        try
        {
            _camera.SetPreviewCallback(null);
            _camera.StopPreview();
            _camera.Release();
            _camera = null;
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"Camera close error: {ex.Message}");
        }
    }

    // Preview → queue
    public void OnPreviewFrame(byte[] data, Camera camera)
    {
        if (data == null || _isDestroyed) return;
        var p = camera.GetParameters();
        var sz = p.PreviewSize;

        var frame = new CameraFrameData(data, sz.Width, sz.Height, _cameraRotation, _mirror);
        if (!_feedFrameQueue.TryAdd(frame, 0))
        {
            // drop frame
        }
    }

    // UI helpers
    private void ShowProgressDialog(string message)
    {
        _mainHandler.Post(() =>
        {
            var act = Context as AppCompatActivity;
            if (act == null) return;
            _progressDialog = new AndroidX.AppCompat.App.AlertDialog.Builder(act)
                .SetMessage(message)
                .SetCancelable(false)
                .Create();
            _progressDialog.Show();
        });
    }

    private void DismissProgressDialog()
    {
        _mainHandler.Post(() =>
        {
            _progressDialog?.Dismiss();
            _progressDialog = null;
        });
    }

    private void UpdateStatus(string message) => _mainHandler.Post(() => _statusText.Text = message);

    // Lifecycle
    public void OnResume()
    {
        _ignoreThreadWhile = false;
        if (_camera == null && !_isDestroyed && _textureView?.IsAvailable == true) OpenCamera();
    }

    public void OnPause() => _ignoreThreadWhile = true;

    public void OnDestroy()
    {
        _isDestroyed = true;

        _recognizeThread?.QuitSafely();
        _feedFrameThread?.QuitSafely();
        try
        {
            _recognizeThread?.Join();
            _feedFrameThread?.Join();
        }
        catch
        {
        }

        CloseCamera();
        _dbHelper?.Close();

        _recognizeDataQueue?.Dispose();
        _feedFrameQueue?.Dispose();

        lock (_enrollLock)
        {
            _lastFrameForEnroll = null;
        }
    }

    // Public
    public string GetCurrentModeString => CurrentMode == FaceDetectionMode.Enrollment ? "Enrollment" : "Recognition";
    public int GetEnrolledUserCount() => _dbHelper?.GetUserCount() ?? 0;

    public void ClearAllUsers()
    {
        try
        {
            var users = _dbHelper.GetAllUsers();
            foreach (var u in users)
            {
                var tok = Encoding.GetEncoding("ISO-8859-1").GetBytes(u.FaceToken);
                MainActivity.FaceHandler?.UnBindGroup(GROUP_NAME, tok);
                MainActivity.FaceHandler?.DeleteFace(tok);
                _dbHelper.DeleteUserByFaceToken(u.FaceToken);
            }

            UpdateStatus("All users cleared");
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"Clear users error: {ex.Message}");
            UpdateStatus("Clear users failed");
        }
    }

    public void SetDetectionMode(FaceDetectionMode mode)
    {
        CurrentMode = mode;
        UpdateStatus(mode == FaceDetectionMode.Enrollment
            ? "Enrollment mode - searching for face..."
            : "Recognition mode - searching for face...");
        Log.Debug("FacePass", $"🔄 Detection mode changed: {mode}");
    }
}

// Supporting classes
public class UserInfo
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string FaceToken { get; set; }
    public string GroupName { get; set; }
    public long CreatedAt { get; set; }
}