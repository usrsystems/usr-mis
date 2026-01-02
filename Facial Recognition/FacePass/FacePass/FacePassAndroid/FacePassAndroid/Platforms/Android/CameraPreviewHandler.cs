using Microsoft.Maui.Handlers;
using Microsoft.Maui;

namespace FacePassAndroid;

public class CameraPreviewHandler : ViewHandler<CameraPreview, CameraPreviewView>
{
    public static IPropertyMapper<CameraPreview, CameraPreviewHandler> CameraPreviewMapper =
        new PropertyMapper<CameraPreview, CameraPreviewHandler>(ViewHandler.ViewMapper);

    public CameraPreviewHandler() : base(CameraPreviewMapper) { }

    protected override CameraPreviewView CreatePlatformView()
    {
        return new CameraPreviewView(Context);
    }
}