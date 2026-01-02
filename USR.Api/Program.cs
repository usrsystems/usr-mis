using ElmahCore;
using ElmahCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
         options =>
         {
             options.CommandTimeout(300);
             options.EnableRetryOnFailure();
             options.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
         });
    options.EnableSensitiveDataLogging(true);
});


builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

builder.Services.AddCors(o => o.AddPolicy("AllowAllOrigins", i =>
{
    i.AllowAnyOrigin()
     .AllowAnyMethod()
      .AllowAnyHeader();
}));

builder.Services.AddHttpsRedirection(options =>
{
    options.RedirectStatusCode = (int)HttpStatusCode.TemporaryRedirect;
    options.HttpsPort = 443;
});


//builder.Services.AddOpenApi();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(c =>
{

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n
                      Enter 'Bearer' [space] and then your token in the text input below.
                      \r\n\r\nExample: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
      {
        {
          new OpenApiSecurityScheme
          {
            Reference = new OpenApiReference
              {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
              },
              Scheme = "oauth2",
              Name = "Bearer",
              In = ParameterLocation.Header,
            },
            new List<string>()
          }
        });
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());

    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "USR MIS API",
        Description = "USR MIS API for Mobile app and related running",
    });
});

builder.Services.AddApiVersioning(config =>
{
    // Specify the default API Version as 1.0
    config.DefaultApiVersion = new ApiVersion(1, 0);
    // If the client hasn't specified the API version in the request, use the default API version number
    config.AssumeDefaultVersionWhenUnspecified = true;
    // Advertise the API versions supported for the particular endpoint
    config.ReportApiVersions = true;

    config.ApiVersionReader = new HeaderApiVersionReader("x-api-version");

});

// Api Authentications
builder.Services.AddControllers()
            .AddJsonOptions(opts =>
            {
                opts.JsonSerializerOptions.PropertyNamingPolicy = null;
                opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
builder.Services.AddElmah<XmlFileErrorLog>(options =>
{
    options.OnPermissionCheck = context => context.User.Identity != null && context.User.Identity.IsAuthenticated;
    options.LogPath = builder.Configuration["DirectorySettings:LogsFolder"];
});
builder.Services.AddCors();
builder.Services.AddRazorPages();

builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressConsumesConstraintForFormFileParameters = true;
                options.SuppressInferBindingSourcesForParameters = true;
                options.SuppressModelStateInvalidFilter = true;
                options.SuppressMapClientErrors = true;
                options.ClientErrorMapping[StatusCodes.Status404NotFound].Link = "https://httpstatuses.com/404";
            });



builder.Services.AddScoped<IDBService, DBService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<IFileService, FileService>();


builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<EnumeratorService>();
builder.Services.AddTransient<GenericService>();
builder.Services.AddTransient<ApiExtensionService>();
builder.Services.AddTransient<AppAuthenticationService>();
builder.Services.AddTransient<DBService>();
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddTransient<IPdfService, PdfService>();
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddScoped<IGenericRepository, GenericRepository<ApplicationDbContext>>();
builder.Services.AddScoped<IGenericService, GenericService>();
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

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = new[] { "application/json", "text/json", "application/xml", "text/xml", "application/pdf", "image/jpeg","image/png"
};
});


builder.Services.AddAuthentication(
        cfg =>
        {
            cfg.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            cfg.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Console.WriteLine($"Auth failed: {context.Exception.Message}");
                    return Task.CompletedTask;
                },
                OnChallenge = context =>
                {
                    Console.WriteLine($"Challenge error: {context.Error}, description: {context.ErrorDescription}");
                    return Task.CompletedTask;
                }
            };

            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["AppSettings:Issuer"],
                ValidAudience = builder.Configuration["AppSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:Secret"]))
            };
        });

builder.Services.AddAuthorization();


var app = builder.Build();



// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    //app.MapOpenApi();
//}

app.UseSwagger();
//app.UseSwaggerUI();
app.UseSwaggerUI(c =>
{
    c.HeadContent = @"
        <style>
            .models { display: none !important; }
        </style>
    ";
});
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors();
app.UseResponseCompression();
app.MapControllers();
app.UseStaticFiles();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
