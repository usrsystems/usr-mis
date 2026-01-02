using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;

namespace USR.Services
{

    public interface IDBService
    {
        string GeneratePassword(int maxSize);

        void AuditTrail(AuditTrail auditTrail, bool? save = false);

        Task AuditTrailAsync(AuditTrail auditTrail, bool? save = false);
        Task<bool> IsGlobal();
        string GetComputerName(string clientIP);
        Task<List<string>> UserProfileByName();
        string Random(string type);
        string DBConnection();
        Task<Boolean> EmailExistsInDB(string Email);
        Task<Boolean> PhoneNumberExistsInDb(string PhoneNumber);
    }
    public class DBService : IDBService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _http;
        private readonly ApplicationUser _applicationUser;
        private readonly UserManager<ApplicationUser> _userManager;
        public static IConfigurationRoot Configuration;
        public static IConfiguration _configuration;
        public DBService(ApplicationDbContext context, IHttpContextAccessor http, IConfiguration configuration, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _http = http;
            try
            {
                if(_http.HttpContext != null)
                {
                    _applicationUser = userManager.GetUserAsync(_http.HttpContext.User).Result;
                }
            }
            catch (Exception)
            {
            }

            _userManager = userManager;
            _configuration = configuration;
        }

        public string GetUserDisplayName()
        {
            return _applicationUser.DisplayName;
        }

        public async Task<bool> IsGlobal()
        {
            return await _userManager.IsInRoleAsync(_applicationUser, "Admin");
        }

        public void AuditTrail(AuditTrail auditTrail, bool? save = false)
        {
            if (_applicationUser != null && string.IsNullOrEmpty(auditTrail.UserId))
                auditTrail.UserId = _applicationUser.Id;

            auditTrail.Date = DateTime.UtcNow.AddHours(3);
            auditTrail.UserAgent = _http.HttpContext.Request.Headers["User-Agent"];
            auditTrail.RequestIpAddress = GetExternalIP();
            _context.AuditTrail.Add(auditTrail);
            if (save == true)
                _context.SaveChanges();
        }

        public async Task AuditTrailAsync(AuditTrail auditTrail, bool? save = false)
        {
            if (_applicationUser != null && string.IsNullOrEmpty(auditTrail.UserId))
                auditTrail.UserId = _applicationUser.Id;

            auditTrail.Date = DateTime.UtcNow.AddHours(3);
            auditTrail.UserAgent = _http.HttpContext.Request.Headers["User-Agent"];
            auditTrail.RequestIpAddress = GetExternalIP();
            _context.AuditTrail.Add(auditTrail);
            if (save == true)
                await _context.SaveChangesAsync();
        }


        public string GetComputerName(string clientIP)
        {
            try
            {
                var hostEntry = Dns.GetHostEntry(clientIP);
                return hostEntry.HostName;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private static string GetExternalIP()
        {
            try
            {
                string externalIP;
                externalIP = (new WebClient()).DownloadString("http://checkip.dyndns.org/");
                externalIP = (new Regex(@"\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}"))
                    .Matches(externalIP)[0].ToString();
                return externalIP;
            }
            catch { return null; }
        }

        public async Task<List<string>> UserProfileByName()
        {
            var userRoles = await _userManager.GetRolesAsync(_applicationUser);
            List<string> userProfiles = new List<string>();

            var role = userRoles.FirstOrDefault();
            if (role != null)
            {
                var userRoleId = await _context.Roles.Where(i => i.Name == role).Select(x => x.Id).SingleAsync();
                userProfiles = await _context.RoleProfiles.Where(p => p.RoleId == userRoleId)
                    .Select(p => p.SystemTask.Parent.Name + ":" + p.SystemTask.Name).ToListAsync();
            }

            return userProfiles;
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
                var number = Random("N");
                var upper = Random("S");
                var lower = Random("l");
                passwords += number + upper + lower;
                return passwords;
            }
        }

        public string Random(string type)
        {
            var data2 = new byte[1];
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

        public string DBConnection()
        {

            try
            {


                string connectionstring = _configuration["ConnectionStrings:DefaultConnection"];
                return connectionstring;
            }
            catch
            {
                return "";
            }
        }

        public async Task<Boolean> EmailExistsInDB(string Email)
        {
            if (await _context.SelfRegisteredPartners.AnyAsync(i => i.Status.Code != "Rejected" && i.Email == Email))
                return true;
            else if (await _context.SelfRegisteredPartners.AnyAsync(i => i.Status.Code != "Rejected" && i.FocalPersonEmail == Email))
                return true;
            else if (await _context.Partners.AnyAsync(i => i.Email == Email))
                return true;
            else if (await _context.SelfRegisteredEnumerators.AnyAsync(i => i.Status.Code != "Rejected" && i.Email == Email))
                return true;
            else if (await _context.Enumerators.AnyAsync(i => i.Email == Email))
                return true;
            else if (await _context.Users.AnyAsync(i => i.Email == Email))
                return true;
            else return false;
        }

        public async Task<Boolean> PhoneNumberExistsInDb(string PhoneNumber)
        {
            if (await _context.SelfRegisteredPartners.AnyAsync(i => i.Status.Code != "Rejected" && i.Telephone == PhoneNumber))
                return true;
            else if (await _context.SelfRegisteredPartners.AnyAsync(i => i.Status.Code != "Rejected" && i.FocalPersonTelephone == PhoneNumber))
                return true;
            else if (await _context.Partners.AnyAsync(i => i.Telephone == PhoneNumber))
                return true;
            else if (await _context.SelfRegisteredEnumerators.AnyAsync(i => i.Status.Code != "Rejected" && i.PhoneNumber == PhoneNumber))
                return true;
            else if (await _context.Enumerators.AnyAsync(i => i.PhoneNumber == PhoneNumber))
                return true;
            else if (await _context.Users.AnyAsync(i => i.PhoneNumber == PhoneNumber))
                return true;
            else return false;
        }

    }
}