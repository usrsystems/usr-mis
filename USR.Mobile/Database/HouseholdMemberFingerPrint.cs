using SQLite;

namespace USR.Mobile.Database
{
    public class HouseholdMemberFingerPrint
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }
        public int? RespondentHouseholdId { get; set; }
        public int? HouseholdMemberId { get; set; }
        public string? Bmp { get; set; }
        public string? Iso { get; set; }
        public string? Wsq { get; set; }
        public byte[]? BmpImage { get; set; }
        public byte[]? IsoImage { get; set; }
        public byte[]? WsqImage { get; set; }
        public int FingerTypeId { get; set; }
        public string? FingerTypeCode { get; set; }

    }

}

