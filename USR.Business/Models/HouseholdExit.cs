namespace USR.Business.Models;

public class HouseholdExit
{
    public int Id { get; set; }
    public int HouseholdId { get; set; }

    [DisplayName("First Name")]
    public string FirstName { get; set; }

    [DisplayName("Middle Name")]
    public string MiddleName { get; set; }

    [DisplayName("Last Name")]
    public string LastName { get; set; }

    [DisplayName("Fourth Name")]
    public string FourthName { get; set; }
    public string BenePhoneNumber { get; set; }

    [DisplayName("Beneficiary No")]
    public string BeneficiaryNo { get; set; }
    public string GeographicalLocation { get; set; }
    public DateTime RegistrationDate { get; set; }

    [DisplayName("Programme No")]
    public string ProgrammeName { get; set; }


    [DisplayName("Exit  Reasons")]
    public string ExitReason { get; set; }
    public DateTime EnrolmentDate { get; set; }

    [DisplayName("Date of Birth")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
    public DateTime DateOfBirth { get; set; }
    public DateTime CreatedOn { get; set; }
    public string CreatedBy { get; set; }
    public string Gender { get; set; }
    public string Srn { get; set; }

    [DisplayName("Enrolment Status")]
    public string Status { get; set; }
}

public class HouseholdEnrolmentsView
{
    public int Id { get; set; }
    public int HouseholdId { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string FourthName { get; set; }
    public string BenePhoneNumber { get; set; }
    public string BeneficiaryNo { get; set; }
    public string GeographicalLocation { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string ProgrammeName { get; set; }
    public string ExitReason { get; set; }
    public DateTime EnrolmentDate { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime CreatedOn { get; set; }
    public string CreatedBy { get; set; }
    public string Gender { get; set; }
    public string Srn { get; set; }
}