namespace USR.Business.Models;

public class CRFHouseholdExceptionSummaryView
{
    public string Exception { get; set; }
    public int RuleId { get; set; }
    public int ImportId { get; set; }
    public int AffectedRecords { get; set; }
}
public class CrfHouseholdMemberExceptionSummaryView
{
    public string Exception { get; set; }
    public int RuleId { get; set; }
    public int ImportId { get; set; }
    public int AffectedRecords { get; set; }
}


public class LatestDevicePositionsView
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int EnumeratorId { get; set; }
    public string Longitude { get; set; }
    public string Latitude { get; set; }
    public string Altitude { get; set; }
    public string Accuracy { get; set; }
    public bool IsOnline { get; set; }
    public DateTime DeviceTime { get; set; }
    public long? RowNum { get; set; }
    public string SerialNumber { get; set; }
    public string DeviceName { get; set; }
    public bool IsActiveDevice { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string IdNumber { get; set; }
    public string Username { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}
