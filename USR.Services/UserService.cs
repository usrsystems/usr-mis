namespace USR.Services
{
    public interface IUserService
    {
        Task<string> ActivateUser(string id);
        Task<string> DeactivateUser(string id);
        string GeneratePassword(int maxSize);
        string LockUser(string id);
        string Random(string type);
        string UnLockUser(string id);
        ApplicationUser Find(string id);
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext db;
        private readonly GenericService _genericService;
        public UserService(ApplicationDbContext db, GenericService genericService)
        {
            this.db = db;
            this._genericService = genericService;
        }

        public ApplicationUser Find(string id)
        {
            return db.Users.Single(a => a.Id == id);
        }
        public void Update(ApplicationUser user)
        {
            db.Users.AddOrUpdate(user);
            db.SaveChanges();
            return;
        }
        public async Task<string> ActivateUser(string id)
        {
            var user = await db.Users.SingleAsync(a => a.Id == id);
            if (user != null)
            {
                user.LockoutEnabled = true;
                user.IsActive = true;
                user.AccessFailedCount = 0;
                user.LockoutEnd = null;
                user.IsLocked = false;
                 _genericService.Update(user);
            }
            else
            {
                id = "";
            }

            return id;
        }

        public async Task<string> DeactivateUser(string id)
        {
            var user = await db.Users.SingleAsync(a => a.Id == id);
            if (user != null)
            {
                user.IsActive = false;
                 _genericService.Update(user);
            }
            else
            {
                id = "";
            }

            return id;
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
                {
                    stringBuilder.Append(chArray2[num % chArray2.Length]);
                }

                passwords = stringBuilder.ToString();
                return Shuffle(passwords + Random("N") + Random("S") + Random("l"));
            }
        }
        public string LockUser(string id)
        {
            var user = db.Users.Single(a => a.Id == id);
            if (user != null)
            {
                user.LockoutEnabled = true;
                user.AccessFailedCount = 5;
                user.LockoutEnd = DateTime.Now.AddYears(100);
                _genericService.Update(user);
            }
            else
            {
                id = "";
            }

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
                        {
                            stringBuilder.Append(charArray[num % charArray.Length]);
                        }

                        passwords = stringBuilder.ToString();
                        return passwords;
                    }

                case "l":
                    {
                        var charArray = "abcdefghijklmnopqrstuvwxyz";

                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                        {
                            stringBuilder.Append(charArray[num % charArray.Length]);
                        }

                        passwords = stringBuilder.ToString();
                        return passwords;
                    }

                case "C":
                    {
                        var charArray = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                        {
                            stringBuilder.Append(charArray[num % charArray.Length]);
                        }

                        passwords = stringBuilder.ToString();
                        return passwords;
                    }

                case "S":
                    {
                        var charArray = "!@#$%^&*()_+-={}|[]:;<>?,./";
                        var stringBuilder = new StringBuilder(2);
                        foreach (var num in data2)
                        {
                            stringBuilder.Append(charArray[num % charArray.Length]);
                        }

                        passwords = stringBuilder.ToString();
                        return passwords;
                    }
            }

            return string.Empty;
        }

        public string UnLockUser(string id)
        {
            var user = db.Users.Single(a => a.Id == id);
            if (user != null)
            {
                user.LockoutEnabled = true;
                user.AccessFailedCount = 0;
                user.LockoutEnd = null;
                user.PasswordChangedOn = DateTime.Now.AddDays(-90);
                _genericService.Update(user);
            }
            else
            {
                id = "";
            }

            return id;
        }
    }
}