using Android.Content;
using Android.Util;
using System.Collections.Generic;
using AG = Android.Graphics;
using AV = Android.Views;

namespace FacePassAndroid;

public class FaceBoxOverlayView : AV.View
{
    public enum FaceDetectionState { Normal, Detecting, Recognized, NotRecognized, Error }

    private readonly List<string> _ids = new();
    private readonly List<AG.Rect> _rects = new();
    private readonly List<FaceDetectionState> _states = new();

    private readonly AG.Paint _paint = new() { AntiAlias = true, StrokeWidth = 8f, };
    private readonly AG.Paint _textPaint = new() { AntiAlias = true, TextSize = 36, };

    private FaceDetectionState _current = FaceDetectionState.Normal;

    private readonly AG.Color NORMAL = AG.Color.White;
    private readonly AG.Color DETECTING = AG.Color.Yellow;
    private readonly AG.Color OK = AG.Color.Green;
    private readonly AG.Color BAD = AG.Color.Red;

    public FaceBoxOverlayView(Context c) : base(c) { Init(); }
    public FaceBoxOverlayView(Context c, IAttributeSet a) : base(c, a) { Init(); }
    public FaceBoxOverlayView(Context c, IAttributeSet a, int d) : base(c, a, d) { Init(); }

    private void Init()
    {
        _paint.SetStyle(AG.Paint.Style.Stroke);
        _textPaint.SetTypeface(AG.Typeface.DefaultBold);
        SetFaceDetectionState(FaceDetectionState.Normal);
    }

    public void SetFaceDetectionState(FaceDetectionState s)
    {
        _current = s;
        var color = s switch
        {
            FaceDetectionState.Normal => NORMAL,
            FaceDetectionState.Detecting => DETECTING,
            FaceDetectionState.Recognized => OK,
            FaceDetectionState.NotRecognized => BAD,
            FaceDetectionState.Error => BAD,
            _ => NORMAL
        };
        _paint.Color = color;
        _textPaint.Color = color;
        Log.Debug("FacePass", $"🎨 Face state: {s}");
    }

    public void AddId(string label) => _ids.Add(label ?? "Unknown");

    public void AddRect(AG.RectF rect, FaceDetectionState state = FaceDetectionState.Normal)
    {
        _rects.Add(new AG.Rect((int)rect.Left, (int)rect.Top, (int)rect.Right, (int)rect.Bottom));
        _states.Add(state);
    }

    public void AddRects(IEnumerable<AG.RectF> rects, FaceDetectionState state = FaceDetectionState.Normal)
    {
        foreach (var r in rects) AddRect(r, state);
    }

    public void Clear() { _rects.Clear(); _ids.Clear(); _states.Clear(); }

    private static string Label(FaceDetectionState s) => s switch
    {
        FaceDetectionState.Normal => "DETECTING",
        FaceDetectionState.Detecting => "IDENTIFYING",
        FaceDetectionState.Recognized => "RECOGNIZED",
        FaceDetectionState.NotRecognized => "NOT RECOGNIZED",
        FaceDetectionState.Error => "ERROR",
        _ => "UNKNOWN"
    };

    protected override void OnDraw(AG.Canvas canvas)
    {
        base.OnDraw(canvas);
        for (int i = 0; i < _rects.Count; i++)
        {
            var rect = _rects[i];
            var state = i < _states.Count ? _states[i] : _current;

            var color = state switch
            {
                FaceDetectionState.Normal => NORMAL,
                FaceDetectionState.Detecting => DETECTING,
                FaceDetectionState.Recognized => OK,
                FaceDetectionState.NotRecognized => BAD,
                FaceDetectionState.Error => BAD,
                _ => NORMAL
            };
            _paint.Color = color; _textPaint.Color = color;

            canvas.DrawRect(rect, _paint);

            string text = Label(state);
            if (i < _ids.Count && !string.IsNullOrEmpty(_ids[i])) text = $"{_ids[i]} - {text}";

            float tx = rect.Left;
            float ty = rect.Top - 10;
            if (ty < _textPaint.TextSize) ty = rect.Bottom + _textPaint.TextSize + 10;

            canvas.DrawText(text, tx, ty, _textPaint);
        }
        Clear(); // like Java, one-shot overlay update
    }

    public void UpdateOverlay() => Post(Invalidate);
    public void AddRectAndUpdate(AG.RectF rect, FaceDetectionState state = FaceDetectionState.Normal) { AddRect(rect, state); UpdateOverlay(); }
    public void SetStateAndUpdate(FaceDetectionState state) { SetFaceDetectionState(state); UpdateOverlay(); }
}