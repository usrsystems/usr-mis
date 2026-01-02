using Newtonsoft.Json.Serialization;

namespace USR.Services
{
    public interface ISmsService
    {
        Task<string> GenerateSmsContentAsync<T>(string templateCode, T model);
        Task SendSmsAsync<T>(string templateCode, T model, string recipientPhoneNumber, string token = null);

        [Post("/token")]
        Task<AccountResponse> SmsLoginAsync(FormUrlEncodedContent vm);

        [Post("/api/SendSMS")]
        Task<SmsResponseVm> SendSmsAsync([Body] SmsVm vm, [Header("Authorization")] string token = null);

    }
    public class SmsService : ISmsService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IGenericService _genericService;
        private readonly IRazorViewRenderer _razorViewRenderer;
        private readonly IConfiguration _configuration;
        private readonly ISmsService _api;
        public SmsService(ApplicationDbContext dbContext, IGenericService genericService, IConfiguration configuration, IRazorViewRenderer razorViewRenderer)
        {
            _dbContext = dbContext;
            _razorViewRenderer = razorViewRenderer;
            _configuration = configuration;
            _genericService = genericService;

            var url = _configuration["SMSSettings:Host"];


            var httpClientHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, certificate, chain, sslPolicyErrors) => true
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            _api = RestService.For<ISmsService>(
                new HttpClient(httpClientHandler)
                {
                    BaseAddress = new Uri(url!),
                    Timeout = TimeSpan.FromMinutes(10)
                },
                new RefitSettings
                {
                    ContentSerializer = new NewtonsoftJsonContentSerializer(
                        new JsonSerializerSettings
                        {
                            ContractResolver = new CamelCasePropertyNamesContractResolver()
                        })
                });
        }

        public async Task<string> GenerateSmsContentAsync<T>(string templateCode, T model)
        {
            var template = await _dbContext.SmsTemplates.FirstOrDefaultAsync(t => t.Code == templateCode);
            if (template == null)
            {
                throw new ArgumentException($"Template with code '{templateCode}' not found.");
            }

            try
            {
                var engine = new RazorLightEngineBuilder()
                    .UseEmbeddedResourcesProject(typeof(SmsService))
                    .SetOperatingAssembly(typeof(SmsService).Assembly)
                    .UseMemoryCachingProvider()
                    .Build();

                string result = await engine.CompileRenderStringAsync("templateKey", template.Template, model);


                return result;
            }
            catch (Exception e)
            {


            }

            return "";
        }

        public async Task SendSmsAsync<T>(string templateCode, T model, string recipientPhoneNumber, string token = null)
        {
            var messageContent = await GenerateSmsContentAsync(templateCode, model);
            if (!string.IsNullOrEmpty(messageContent))
            {
                if (string.IsNullOrEmpty(token))
                {
                    var smsTokenResponse = await SmsLoginAsync(new FormUrlEncodedContent([
                        new KeyValuePair<string, string>("username", _configuration["SMSSettings:Username"]),
                    new KeyValuePair<string, string>("password", _configuration["SMSSettings:Password"]),
                    new KeyValuePair<string, string>("grant_type", "password")
                    ]));
                    token = smsTokenResponse.access_token;
                }
                var smsVm = new SmsVm
                {
                    mobile = recipientPhoneNumber,

                    message = messageContent,
                    senderid = _configuration["SMSSettings:SenderId"]
                };

                var response = await SendSmsAsync(smsVm, $"Bearer {token}");

                var logSmsToDatabase = await _genericService.QuerySingleOrDefaultAsync<int>("LogSMSMessage", new
                {
                    TemplateCode = templateCode,
                    RequestData = JsonConvert.SerializeObject(smsVm),
                    Response = JsonConvert.SerializeObject(response)
                });
            }
        }
        public async Task<AccountResponse> SmsLoginAsync(FormUrlEncodedContent vm)
        {
            return await _api.SmsLoginAsync(vm);
        }

        public async Task<SmsResponseVm> SendSmsAsync(SmsVm vm, string token)
        {
            return await _api.SendSmsAsync(vm, token);
        }

    }
}