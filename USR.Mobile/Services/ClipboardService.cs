using System;
using USR.Mobile.Interface;

namespace USR.Mobile.Services
{
	public class ClipboardService : IClipboardService
    {
        public Task<string> GetTextAsync()
        {
            return Task.FromResult(string.Empty);
        }

        public Task SetTextAsync(string text)
        {
            return Task.CompletedTask;
        }

        public Task ClearAsync()
        {
            return Task.CompletedTask;
        }
        
        public void DisableClipboard()
        {
            Clipboard.ClipboardContentChanged -= ClipboardContentChanged;
        }

        private void ClipboardContentChanged(object sender, EventArgs e)
        {
            // Clear clipboard content or handle the event as desired
            Clipboard.SetTextAsync(string.Empty);
        }
        
    }
}