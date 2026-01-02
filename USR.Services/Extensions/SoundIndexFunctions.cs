using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Services.Extensions
{
    public static class SoundIndexFunctions
    {
        [DbFunction("SOUNDEX", IsBuiltIn = true)]
        public static string Soundex(string input) => throw new NotImplementedException();
    }
}
