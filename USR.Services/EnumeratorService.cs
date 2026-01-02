namespace USR.Services
{
    public interface IEnumeratorService
    {
        ApiStatus ValidateAppVersion(string appVersionStr);
        Task<int> ActivateEnumerator(int id);
        Task<int>  DeactivateEnumerator(int id, string userId);
        string GeneratePin(int maxSize);
        string GenerateSRN(int districtId);
        string GeneratePassword(int maxSize);
        int LockEnumerator(int id);
        string Shuffle(string list);
        string Random(string type);
        int UnLockEnumerator(int id);
    }

    public class EnumeratorService : IEnumeratorService
    {
        private readonly ApplicationDbContext db;
        private readonly IConfiguration _config;
        public EnumeratorService(ApplicationDbContext db, IConfiguration config)
        {
            this.db = db;
            _config = config;
        }
        public ApiStatus ValidateAppVersion(string appVersionStr)
        {
            var strVersion = _config.GetSection("AppSettings:MinimumAllowedAppVersion").Value;
            float minAppVersion = float.Parse(strVersion, CultureInfo.InvariantCulture.NumberFormat);

            var x = new ApiStatus
            {
                Error = "Depricated_App_Version",
                ErrorDescription = $"Your app version is lower than the minimum recommended version({minAppVersion}). Please update the app and try again."
            };

            if (string.IsNullOrEmpty(appVersionStr))
            {
                return x;
            }

            try
            {
                appVersionStr = appVersionStr.Replace("TEST", "");
                float appVersion = float.Parse(appVersionStr, CultureInfo.InvariantCulture.NumberFormat);

                if (appVersion >= minAppVersion)
                {
                    x = new ApiStatus
                    {
                        Error = null
                    };
                }
            }
            catch (Exception ex)
            {
                x.ErrorDescription += "\nException: " + ex.Message + "\n" + ex?.InnerException?.Message;
            }

            return x;
        }

        public async Task<int> ActivateEnumerator(int id)
        {
            var enumerator =  await db.Enumerators.FirstOrDefaultAsync(a => a.Id == id);
            if (enumerator != null)
            {
                enumerator.LockoutEnabled = true;
                enumerator.IsActive = true;
                enumerator.AccessFailedCount = 0;
                enumerator.LockoutEndDateUtc = DateTime.Now;
                db.Enumerators.AddOrUpdate(enumerator);
                 await db.SaveChangesAsync();
            }
            else
                id = 0;

            return id;
        }

        public async Task<int> DeactivateEnumerator(int id, string userId)
        {
            var enumerator =  await db.Enumerators.FirstOrDefaultAsync(a => a.Id == id);
            if (enumerator != null)
            {
                enumerator.LockoutEnabled = true;
                enumerator.AccessFailedCount = 6;
                enumerator.IsActive = false;
                enumerator.LockoutEndDateUtc = DateTime.Now.AddYears(100);
                enumerator.DeactivatedById = userId;
                enumerator.DeactivatedOn = DateTime.Now;
                db.Enumerators.AddOrUpdate(enumerator);
                 await db.SaveChangesAsync();
            }
            else
                id = 0;

            return id;
        }

        public string GeneratePin(int maxSize)
        {
            var passwords = string.Empty;
            var chArray1 = new char[52];
            var chArray2 = "1234567890".ToCharArray();
            var data1 = new byte[1];

            using (var cryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                cryptoServiceProvider.GetNonZeroBytes(data1);
                var data2 = new byte[maxSize];
                cryptoServiceProvider.GetNonZeroBytes(data2);
                var stringBuilder = new StringBuilder(maxSize);
                foreach (var num in data2)
                    stringBuilder.Append(chArray2[(int)num % chArray2.Length]);
                passwords = stringBuilder.ToString();
                var randomPass = Shuffle(passwords);
                return randomPass.Substring(0, maxSize);
            }
        }
        public string GenerateSRN(int districtId)
        {
            var srn = "";
            var districtCode = db.Districts.Find(districtId).Code;
            var pin = GeneratePin(6);
            srn = districtCode + pin;
            while (db.Households.Any(i => i.Srn == srn))
            {
                pin = GeneratePin(6);
                srn = districtCode + pin;
            }
            return srn;
        }

        public string GeneratePassword(int maxSize)
        {
            var passwords = string.Empty;
            var chArray1 = new char[52];
            var chArray2 = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^*()_+".ToCharArray();
            var data1 = new byte[1];
            using (var cryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                cryptoServiceProvider.GetNonZeroBytes(data1);
                var data2 = new byte[maxSize];
                cryptoServiceProvider.GetNonZeroBytes(data2);
                var stringBuilder = new StringBuilder(maxSize);
                foreach (var num in data2)
                    stringBuilder.Append(chArray2[(int)num % chArray2.Length]);
                passwords = stringBuilder.ToString();
                return Shuffle(Random("N") + passwords + Random("S") + Random("l"));
            }
        }

        public int LockEnumerator(int id)
        {
            var enumerator = db.Enumerators.Single(a => a.Id == id);
            if (enumerator != null)
            {
                enumerator.LockoutEnabled = true;
                enumerator.AccessFailedCount = 6;
                enumerator.LockoutEndDateUtc = DateTime.Now.AddYears(100);
                db.Enumerators.AddOrUpdate(enumerator);
                db.SaveChanges();
            }
            else
                id = 0;

            return id;
        }





        public string Shuffle(string list)
        {
            Random R = new Random();
            int index;
            List<char> chars = new List<char>(list);
            StringBuilder sb = new StringBuilder();
            while (chars.Count > 0)
            {
                index = R.Next(chars.Count);
                sb.Append(chars[index]);
                chars.RemoveAt(index);
            }
            return sb.ToString();
        }

        public string Random(string type)
        {
            var data2 = new byte[2];
            var passwords = string.Empty;
            switch (type)
            {
                case "N":
                    {
                        var charArray = "0123456789";
                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                            stringBuilder.Append(charArray[(int)num % charArray.Length]);
                        passwords = stringBuilder.ToString();
                        return passwords;
                    }

                case "l":
                    {
                        var charArray = "abcdefghijklmnopqrstuvwxyz";

                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                            stringBuilder.Append(charArray[(int)num % charArray.Length]);
                        passwords = stringBuilder.ToString();
                        return passwords;
                    }

                case "C":
                    {
                        var charArray = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                            stringBuilder.Append(charArray[(int)num % charArray.Length]);
                        passwords = stringBuilder.ToString();
                        return passwords;
                    }

                case "S":
                    {
                        var charArray = "!@#$%^&*()_+-={}|[]:;<>?,~/";
                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                            stringBuilder.Append(charArray[(int)num % charArray.Length]);
                        passwords = stringBuilder.ToString();
                        return passwords;
                    }
            }

            return string.Empty;
        }

        public int UnLockEnumerator(int id)
        {
            var enumerator = db.Enumerators.Single(a => a.Id == id);
            if (enumerator != null)
            {
                enumerator.LockoutEnabled = true;
                enumerator.AccessFailedCount = 0;
                enumerator.LockoutEndDateUtc = DateTime.Now.AddDays(-1);
                db.Enumerators.AddOrUpdate(enumerator);
                db.SaveChanges();
            }
            else
                id = 0;

            return id;
        }

      
    }
}