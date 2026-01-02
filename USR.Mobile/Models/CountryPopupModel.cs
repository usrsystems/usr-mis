using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Models
{
    public class CountryPopupModel : LocalBaseViewModel
    {
        private string _flagUrl;

        private string _countryName;

        private string _countryCode;

        public string FlagUrl
        {
            get => _flagUrl;
            set => SetProperty(ref _flagUrl, value);
        }

        public string CountryName
        {
            get => _countryName;
            set => SetProperty(ref _countryName, value);
        }

        public string CountryCode
        {
            get => _countryCode;
            set => SetProperty(ref _countryCode, value);
        }
      
    }
}