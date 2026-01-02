using System;
namespace QA.Mobile.Interface
{
	public interface IClipboardService
	{
        void DisableClipboard();
        Task<string> GetTextAsync();
        Task SetTextAsync(string text);
        Task ClearAsync();
    }
}

