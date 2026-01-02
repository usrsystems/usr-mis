using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace USR.Api.Services
{
    // BasicAuthenticationHandler.cs
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly ApplicationDbContext _context;
        public BasicAuthenticationHandler(
            ApplicationDbContext context,
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock
            ): base(options, logger, encoder, clock)
        {
            _context = context;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            Response.Headers.Add("WWW-Authenticate", "Basic");

            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return Task.FromResult(AuthenticateResult.Fail("Authorization header missing."));
            }

            // Get authorization key
            var authorizationHeader = Request.Headers["Authorization"].ToString();
            var authHeaderRegex = new Regex(@"Basic (.*)");

            if (!authHeaderRegex.IsMatch(authorizationHeader))
            {
                return Task.FromResult(AuthenticateResult.Fail("Authorization code not formatted properly."));
            }

            var authBase64 = Encoding.UTF8.GetString(Convert.FromBase64String(authHeaderRegex.Replace(authorizationHeader, "$1")));
            var authSplit = authBase64.Split(Convert.ToChar(":"), 2);
            var authUsername = authSplit[0];
            var authPassword = authSplit.Length > 1 ? authSplit[1] : throw new Exception("Unable to get password");

			/*if (authUsername != "roundthecode" || authPassword != "roundthecode")
            {
                return Task.FromResult(AuthenticateResult.Fail("The username or password is not correct."));
            }*/

			try
			{
                var passwordHash = EasyMD5.Hash(authPassword);

				Enumerator user = _context.Enumerators.Where(en => en.Username == authUsername).FirstOrDefault();

                if (user != null && (user.PasswordHash.Equals(passwordHash) || user.PasswordHash.Equals(authPassword)))
                {
                    var authenticatedUser = new AuthenticatedUser("BasicAuthentication", true, user.Username);

                    var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(authenticatedUser));

                    return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(claimsPrincipal, Scheme.Name)));
                }
                else
                {
                    return Task.FromResult(AuthenticateResult.Fail("The username or password is not correct."));
                }
            }
            catch(Exception ex)
			{
                return Task.FromResult(AuthenticateResult.Fail(ex.Message));
            }
            
        }
    }

    // BasicAuthorizationAttribute.cs
    public class BasicAuthorizationAttribute : AuthorizeAttribute
	{
		public BasicAuthorizationAttribute()
		{
			Policy = "BasicAuthentication";
		}
	}

	public class AuthenticatedUser : IIdentity
	{
		public AuthenticatedUser(string authenticationType, bool isAuthenticated, string name)
		{
			AuthenticationType = authenticationType;
			IsAuthenticated = isAuthenticated;
			Name = name;
		}

		public string AuthenticationType { get; }

		public bool IsAuthenticated { get; }

		public string Name { get; }
	}
}
