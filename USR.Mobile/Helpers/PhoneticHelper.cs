using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Helpers
{
    public static class PhoneticHelper
    {
        public static string ToSoundex(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";

            name = name.ToUpperInvariant();

            char firstLetter = name[0];

            // Soundex mapping table
            static char MapChar(char c) => c switch
            {
                'B' or 'F' or 'P' or 'V' => '1',
                'C' or 'G' or 'J' or 'K' or 'Q' or 'S' or 'X' or 'Z' => '2',
                'D' or 'T' => '3',
                'L' => '4',
                'M' or 'N' => '5',
                'R' => '6',
                _ => '0'
            };

            var sb = new StringBuilder();
            char lastDigit = MapChar(firstLetter);

            // Start from the second character
            for (int i = 1; i < name.Length; i++)
            {
                char mapped = MapChar(name[i]);
                if (mapped != '0' && mapped != lastDigit)
                {
                    sb.Append(mapped);
                    lastDigit = mapped;
                }
            }

            // Pad or trim to 3 digits after the first letter
            return (firstLetter + sb.ToString()).PadRight(4, '0').Substring(0, 4);
        }
    }

}
