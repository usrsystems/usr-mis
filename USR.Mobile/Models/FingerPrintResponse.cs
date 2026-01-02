using System;
namespace USR.Mobile.Models
{
	public class FingerPrintResponse
	{
        public string ImagePath { get; set; }
        public byte[] FingerImage { get; set; }
        public byte[] FingerJPEGImage { get; set; }
    }
}

