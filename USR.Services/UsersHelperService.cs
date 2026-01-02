using BoldReports.Processing.ObjectModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.ViewModels.Emails;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace USR.Services
{
    public interface IUsersHelperService
    {
        Task<ApplicationUser> CreateUser(CreateUserVm vm);
    }

    public class CreateUserVm
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string FourthName { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string CreatedByUserId { get; set; }
        public string ApprovedByUserId { get; set; }
        public string RoleName { get; set; }

    }
    public class UsersHelperService : IUsersHelperService
    {
        private ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly DBService _dbService;
        private readonly IConfiguration _config;
        private readonly ILogService _logService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUrlHelper _urlHelper;


        public UsersHelperService (ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService, DBService dBService,
            IConfiguration config,
            IUrlHelperFactory urlHelperFactory,
            IActionContextAccessor actionContextAccessor,
            ILogService logService,
            RoleManager<ApplicationRole> roleManager
            )
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
            _dbService = dBService;
            _config = config;
            _logService = logService;
            _roleManager = roleManager;
            _urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext);
        }

        public async Task<ApplicationUser> CreateUser (CreateUserVm vm)
        {
            //check if user already exists
            var existingUser = await _userManager.FindByNameAsync(vm.Email);
            if (existingUser != null)
            {
                await _userManager.AddToRoleAsync(existingUser, vm.RoleName);
                return existingUser;
            }

            //bad duplicate of Users/Create
            var password = _dbService.GeneratePassword(6);
            password = $"P{password}"; //added the capital P coz the _dbService.GeneratePassword method does not always have an
                                       //uppercase letter hence user creation fails coz pwd does not meet requirements
            var user = new ApplicationUser
            {
                PasswordChangedOn = null,
                CreatedOn = DateTime.Now,
                LockoutEnabled = true,
                PhoneNumberConfirmed = false,
                EmailConfirmed = false,
                CreatedById = vm.CreatedByUserId,
                Email = vm.Email,
                UserName = vm.Email,
                FirstName = vm.FirstName,
                MiddleName = vm.SecondName,
                LastName = vm.ThirdName,
                FourthName = vm.FourthName,
                PhoneNumber = vm.PhoneNumber,
                IsApproved = true,
                IsActive = true,
                ApprovedById = vm.ApprovedByUserId,
                ApprovedOn = DateTime.UtcNow.AddHours(3)
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, vm.RoleName);
                user.RoleId = await _context.Roles.Where(i => i.Name == vm.RoleName).Select(x => x.Id).SingleOrDefaultAsync();
                _context.Update(user);
                await _context.SaveChangesAsync();

                user.LastPasswordChangedDate = null;
                await _context.SaveChangesAsync();
                await _logService.AuditTrailAsync(new AuditTrailVm
                {
                    UserId = $"{vm.CreatedByUserId}",
                    TableName = "User",
                    ModuleRightCode = "USER:MODIFIER",
                    Record = $"{JsonConvert.SerializeObject(user)}",
                    WasSuccessful = true,
                    Description = "User Modified Successfully"
                });

                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = _urlHelper.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = user.Id, code },
                    protocol: "https");

                var emailModel = new EmailViewModel<PartnerApprovalEmail>
                {
                    To = user.Email,
                    Subject = "Partner User Account Approval",
                    Email = new PartnerApprovalEmail
                    {
                        FirstName = user.FirstName,
                        UserName = user.Email,
                        Password = password,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        PortalLink = _config.GetSection("HostingSettings:PortalLink").Value,
                        ConfirmationLink = callbackUrl
                    }
                };

                await _emailService.SendEmailAsync(emailModel);

                //add tasks to role
                var partnerRole = await _roleManager.FindByNameAsync(vm.RoleName);
                if (partnerRole != null)
                {
                    var dataSharingTask = await _context.SystemTasks.Where(t => t.Name == "Data Sharing").FirstOrDefaultAsync();
                    var dataRequestTask = await _context.SystemTasks.Where(t => t.Name == "Data Requests").FirstOrDefaultAsync();
                    if (dataRequestTask != null)
                    {
                        var dataRequestTasks = await _context.SystemTasks.Where(t => t.ParentId == dataRequestTask.Id).ToListAsync();
                        dataRequestTasks.Add(dataSharingTask);
                        dataRequestTasks.Add(dataRequestTask);

                        foreach (var task in dataRequestTasks)
                        {
                            if (task.Name != "APPROVAL")
                            {
                                var existingRoleProfile = await _context.RoleProfiles.Where(t => t.TaskId == task.Id && t.RoleId == partnerRole.Id).FirstOrDefaultAsync();
                                if (existingRoleProfile == null)
                                {
                                    var roleProfile = new RoleProfile
                                    {
                                        TaskId = task.Id,
                                        RoleId = partnerRole.Id
                                    };

                                    _context.RoleProfiles.Add(roleProfile);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }
                    }
                }

                //Got issues!!

                await _emailService.SendEmailAsync(new EmailViewModel<ConfirmEmail>
                {
                    Subject = "Welcome and Confirm your account",
                    FirstName = user.FirstName,
                    To = user.Email,
                    Email = new ConfirmEmail()
                    {
                        Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        PortalLink = _config.GetSection("HostingSettings:PortalLink").Value,
                        ConfirmationLink = callbackUrl,
                        Password = password,
                        FirstName = user.FirstName,
                        UserName = user.Email
                    }
                });
            }
            return user;
        }
    }
}
