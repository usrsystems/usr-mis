using System;
using Microsoft.EntityFrameworkCore;

namespace USR.ViewModels.MobileApp
{
	public class HouseholdMemberFingerprintViewModel
	{
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public int HouseholdMemberId { get; set; }
        public string FingerPrintJPEGImage { get; set; }
        public string FingerPrintTemplate { get; set; }
        public string FingerPrintWSQImage { get; set; }
        public int HandTypeId { get; set; }
        public int FingerTypeId { get; set; }
    }
}

