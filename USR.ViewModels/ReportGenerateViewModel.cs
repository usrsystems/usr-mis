using AutoMapper;
using DinkToPdf;
namespace USR.ViewModels;

public class ReportGenerateViewModel<T>
{
    public string Title { set; get; }
    public string FileName { set; get; }
    public string Source { set; get; }
    public string Path { set; get; }
    public string Method { set; get; }
    public string Url { set; get; }
    public string User { set; get; }
    public string DateGenerated { set; get; }
    public string ExportType { set; get; }
    [Ignore]
    public T FilterModel { set; get; }
    [Ignore]
    public List<T> ListModel { set; get; }
    [Ignore]
    public T Model { set; get; }
    public Orientation PageOrientation { get; set; } = Orientation.Portrait;
    public PaperKind PaperKind { get; set; } = PaperKind.A3;

    public string PaymentCycle { set; get; }
    public string ReportTitle { set; get; }

}
public class DownloadTrack
{
    public string User { get; set; }
    public string Link { get; set; }
    public string Time { get; set; }
    public string ReportTitle { get; set; }
}
