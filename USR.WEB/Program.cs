
using DinkToPdf;
using DinkToPdf.Contracts;
using Hangfire;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.AspNetCore.ResponseCompression;

using QRCoder;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using USR.Web;
using XmlFileErrorLog = ElmahCore.XmlFileErrorLog;

var builder = WebApplication.CreateBuilder(args);

var _configuration = builder.Configuration;

string license = File.ReadAllText(Path.Combine(builder.Environment.ContentRootPath, "BoldLicense.txt"), Encoding.UTF8);

BoldLicenseProvider.RegisterLicense(license);


// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
         options =>
      {
          options.CommandTimeout(300);
          options.EnableRetryOnFailure();
          options.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
      });
    options.EnableSensitiveDataLogging(false);
});


builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

// Add Hangfire services
//builder.Services.AddHangfire(configuration =>
//    configuration.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"),
//        new Hangfire.SqlServer.SqlServerStorageOptions
//        {
//            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
//            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
//            QueuePollInterval = TimeSpan.Zero, // Faster polling for background jobs
//            UseRecommendedIsolationLevel = true,
//            UsePageLocksOnDequeue = true,
//            DisableGlobalLocks = true // Recommended for performance on SQL Server
//        }));
//builder.Services.AddHangfireServer();



builder.Services.AddResponseCaching();

builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

builder.Services.AddRazorPages();

builder.Services.AddCors(o => o.AddPolicy("AllowAllOrigins", i =>
{
    i.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
}));

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(int.Parse(builder.Configuration.GetSection("Settings").GetChildren().FirstOrDefault(x => x.Key == "IdleTimeout")?.Value ?? "180"));
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

});

builder.Services.AddDistributedMemoryCache();

// Add application services.
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 1073741824; // IGB
});

if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
{
    string architectureFolder = (IntPtr.Size == 8) ? "64 bit" : "32 bit";

    string ext = "";

    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
    {
        ext = ".so";
    }

    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
    {
        ext = ".dll";
    }

    if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
    {
        ext = ".dylib";
    }

    string wkHtmlToPdfPath = Path.Combine(Directory.GetCurrentDirectory(),
        $"wkhtmltox\\{architectureFolder}\\libwkhtmltox{ext}");

    if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
    {
        wkHtmlToPdfPath = wkHtmlToPdfPath.Replace(@"\", @"/");
    }
    CustomAssemblyLoadContext context = new();
    context.LoadUnmanagedLibrary(wkHtmlToPdfPath);
}

var config = new MapperConfiguration(
cfg =>
{
    if (cfg != null)
    {
        cfg.SourceMemberNamingConvention = new PascalCaseNamingConvention();
        cfg.DestinationMemberNamingConvention = new PascalCaseNamingConvention();
        cfg.AllowNullDestinationValues = true;
        cfg.AddProfile(new AutomapperProfile());
    }
});
var mapper = config.CreateMapper();

builder.Services.AddSingleton(mapper);
builder.Services.AddTransient<IDataRequestService, DataRequestService>();
builder.Services.AddScoped<IGenericService, GenericService>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<IFileService, FileService>();
builder.Services.AddTransient<ISmsService, SmsService>();
builder.Services.AddTransient<IRazorViewRenderer, RazorViewRenderer>();
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IDBService, DBService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddTransient<IExcelService, ExcelService>();
builder.Services.AddTransient<IPdfService, PdfService>();
builder.Services.AddTransient<IRazorViewRenderer, RazorViewRenderer>();
builder.Services.AddTransient<IEnumeratorService, EnumeratorService>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<DBService>();
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<EnumeratorService>();
builder.Services.AddTransient<GenericService>();
builder.Services.AddTransient<IExportService, ExportService>();
builder.Services.AddTransient<QRCodeGenerator>();
builder.Services.AddTransient<IQRCodeGenerationService, QRCodeGenerationService>();
builder.Services.AddTransient<ISelectHelperService, SelectHelperService>();
builder.Services.AddScoped<IGenericRepository, GenericRepository<ApplicationDbContext>>();
builder.Services.AddScoped<IGenericService, GenericService>();
// builder.Services.AddScoped<ISeederService, SeederService>();
builder.Services.AddElmah<XmlFileErrorLog>(options =>
{
    options.Path = "admin/errors";
    options.OnPermissionCheck = context => context.User.Identity.IsAuthenticated;
    options.LogPath = _configuration["DirectorySettings:LogsFolder"];
});
builder.Services.AddTransient<ISelectHelperService, SelectHelperService>();
builder.Services.AddTransient<IUsersHelperService, UsersHelperService>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>

    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddScoped<DecryptReferenceFilter>();

builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 443;
});

   builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
                Instance = context.HttpContext.Request.Path
            };
            return new BadRequestObjectResult(problemDetails);
        };
    });

builder.Services.AddProblemDetails();

builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(60);
});

builder.Services
    .AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, MyUserClaimsPrincipalFactory>()
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
        options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
    })
    .AddCookie(options =>
    {
        options.SessionStore = new MemoryCacheTicketStore();
        options.ExpireTimeSpan = TimeSpan.FromMinutes(int.Parse(builder.Configuration.GetSection("Settings").GetChildren().FirstOrDefault(x => x.Key == "IdleTimeout")?.Value ?? "120")); ;
        options.SlidingExpiration = true;
        options.Cookie.Name = ".USR.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });


builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(int.Parse(builder.Configuration.GetSection("Settings").GetChildren().FirstOrDefault(x => x.Key == "IdleTimeout")?.Value ?? "120"));
    options.LoginPath = "/Identity/Account/Login";
    options.SlidingExpiration = true;
});


builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Permission", policyBuilder =>
    {
        policyBuilder.Requirements.Add(new PermissionAuthorizationRequirement());
    });
});

builder.Services.AddResponseCompression(options =>
{
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                new[] {
                    "image/svg+xml",
                    "text/plain",
                    "text/css",
                    "application/javascript",
                    "text/html",
                    "application/xml",
                    "text/xml",
                    "application/json",
                    "text/json", });
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    // Disable on Live
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
    app.UseHsts();
}

//var options = ((IApplicationBuilder)app).ApplicationServices.GetRequiredService<IOptions<RequestLocalizationOptions>>();
//app.UseRequestLocalization(options.Value);

// Configure localization middleware
var supportedCultures = new[] { "en" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);


FileExtensionContentTypeProvider contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".apk"] = "application/vnd.android.package-archive";
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypes
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Directory.GetCurrentDirectory()),
    ServeUnknownFileTypes = true
});


app.UseElmah();
app.UseMiddleware<GlobalExceptionHandler>();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCookiePolicy();
app.UseExceptionHandler();
app.UseSession();
app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

#if !DEBUG
app.UseResponseCompression();
#endif

app.UseCookiePolicy();
app.UseSession();
app.UseCors();

app.MapControllerRoute(
    name: "adminRoute",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
//Launch the application
await app.RunAsync();

