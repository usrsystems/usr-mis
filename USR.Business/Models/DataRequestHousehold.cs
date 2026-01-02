namespace USR.Business.Models;

public class DataRequestHousehold
{
    public int Id { get; set; }
    public int HouseholdId { get; set; }
    public Household Household { get; set; }
    public int DataRequestId { get; set; }
    public DataRequest DataRequest { get; set; }
}

public class DataRequestSharedHouseholdsView
{

    public string Srn { get; set; }
    public int DataRequestId { get; set; }
    public int HouseholdId { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string OtherNames { get; set; }
    public string IdentityNumber { get; set; }
    public double? WelfareScore { get; set; }
    public string State { get; set; }
    public string District { get; set; }
    public string Community { get; set; }
    public string IdentityType { get; set; }
    public string PhoneNumber { get; set; }
    public string PartnerName { get; set; }
}

public class DataRequestLog
{
    public int Id { get; set; }
    public int DataRequestId { get; set; }
    public int HouseholdId { get; set; }
    public string UserId { get; set; }
    public DateTime? LoggedOn { get; set; }
}
public class HouseholdsPendingSharingView
{

    public string Srn { get; set; }
    public int HouseholdId { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string OtherNames { get; set; }
    public string IdentityNumber { get; set; }
    public double? WelfareScore { get; set; }
    public string State { get; set; }
    public string District { get; set; }
    public string Community { get; set; }
    public string IdentityType { get; set; }
    public string PhoneNumber { get; set; }
}



public class SharedHouseholdsPendingFeedBackView
{
    public string Srn { get; set; }
    public int DataRequestId { get; set; }
    public int HouseholdId { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string OtherNames { get; set; }
    public string IdentityNumber { get; set; }
    public double? WelfareScore { get; set; }
    public string State { get; set; }
    public string District { get; set; }
    public string Community { get; set; }
    public string IdentityType { get; set; }
    public string PhoneNumber { get; set; }
    public string PartnerName { get; set; }
}

public class SharedHouseholdsWithFeedBackView
{
    public string Srn { get; set; }
    public int DataRequestId { get; set; }
    public int HouseholdId { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string OtherNames { get; set; }
    public string IdentityNumber { get; set; }
    public double? WelfareScore { get; set; }
    public string State { get; set; }
    public string District { get; set; }
    public string Community { get; set; }
    public string IdentityType { get; set; }
    public string PhoneNumber { get; set; }
    public string PartnerName { get; set; }
}
