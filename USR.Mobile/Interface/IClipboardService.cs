using System;
namespace USR.Mobile.Interface
{
	public interface IClipboardService
	{
        void DisableClipboard();
        Task<string> GetTextAsync();
        Task SetTextAsync(string text);
        Task ClearAsync();
    }
}

