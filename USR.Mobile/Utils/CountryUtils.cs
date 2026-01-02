using PhoneNumbers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Models;

namespace USR.Mobile.Utils
{
    public static class CountryUtils
    {
        public static List<RegionInfo> GetCountriesByIso3166()
        {
            var countries = new List<RegionInfo>();
            foreach (var cultureName in CultureInfo.GetCultures(CultureTypes.SpecificCultures).Select(c => c.Name))
            {
                var info = new RegionInfo(cultureName);
                // Ensure the country is not already added
                if (countries.All(p => p.Name != info.Name))
                {
                    countries.Add(info);
                }
            }
            return countries.OrderBy(p => p.EnglishName).ToList();
        }

        public static CountryPopupModel GetCountryModelByName(string countryName)
        {
            var phoneNumberUtil = PhoneNumberUtil.GetInstance();
            var isoCountries = GetCountriesByIso3166();
            var regionInfo = isoCountries.FirstOrDefault(c => c.EnglishName == countryName);
            return regionInfo != null
                ? new CountryPopupModel
                {
                    CountryCode = phoneNumberUtil.GetCountryCodeForRegion(regionInfo.TwoLetterISORegionName).ToString(),
                    CountryName = regionInfo.EnglishName,
                    FlagUrl = $"https://hatscripts.github.io/circle-flags/flags/{regionInfo.TwoLetterISORegionName.ToLower()}.svg",
                }
                : new CountryPopupModel
                {
                    CountryName = countryName
                };
        }
    }
}