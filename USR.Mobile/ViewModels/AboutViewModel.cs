using USR.Mobile.Interface;
using System.Windows.Input;

namespace USR.Mobile.ViewModels
{
    public class AboutViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;

        public AboutViewModel(IApi api)
        {
            _api = api;
            Title = "About";
            Link = "";
        }

        private string link = string.Empty;

        public string Link
        {
            get { return link; }
            set { SetProperty(ref link, value); }
        }

        public ICommand OpenWebCommand { get; }
    }
}
