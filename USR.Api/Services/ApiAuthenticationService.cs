namespace USR.Api.Services
{
    public interface IAppAuthenticationService
    {
        Task<MobileToken> AuthenticateUserAsync(string username, string password);

        Task<Token> AuthenticateASPUserAsync(string email, string password);

        TokenValidator ValidateToken(string AccessTokenValue);
        
        Enumerator GetUser(string username, string password);
    }

    public class AppAuthenticationService : IAppAuthenticationService
    {
        private readonly ApplicationDbContext _context;
        public readonly IConfiguration Configuration;
        public AppAuthenticationService(ApplicationDbContext context, IConfiguration vConfiguration)
        {
            _context = context;
            Configuration = vConfiguration;
        }

        public Enumerator GetUser(string username, string password)
        {
            var user = _context.Enumerators.SingleOrDefault(x => x.Username == username);
            var isValid = PasswordHasher.VerifyIdentityV3Hash(password, user.PasswordHash);
            if (isValid)
                return user;
            else
            {
                return null;
            }
        }

        public TokenValidator ValidateToken(string AccessTokenValue)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = GetValidationParameters();

                SecurityToken validatedToken;

                IPrincipal principal = tokenHandler.ValidateToken(AccessTokenValue, validationParameters, out validatedToken);
                var userspecifics = $"{validatedToken}".Replace("{\"alg\":\"HS256\",\"typ\":\"JWT\"}.", "");
                var user = JsonConvert.DeserializeObject<TokenValidator>(userspecifics);

                return user;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private TokenValidationParameters GetValidationParameters()
        {
            var apiKey = Configuration["AppSettings:Secret"];
            var key = Encoding.ASCII.GetBytes(apiKey);

            return new TokenValidationParameters()
            {
                ValidateLifetime = true,
                ValidateAudience = false,
                ValidateIssuer = false,
                IssuerSigningKey = new SymmetricSecurityKey(key) // The same key as the one that generate the token
            };
        }


        public async Task<MobileToken> GetMobileAppUserTokenAsync(string username)
        {
            MobileToken tokenVm = null;

            try
            {
                var user = await _context.Enumerators.FirstOrDefaultAsync(x => x.Username == username);
                if (user == null)
                {
                    return null;
                }
                // authentication successful so generate jwt token
                var tokenHandler = new JwtSecurityTokenHandler();
                var apiKey = Configuration["AppSettings:Secret"];
                int expiryHours = int.Parse(Configuration["AppSettings:TokenExpiryHours"]);
                var key = Encoding.ASCII.GetBytes(apiKey);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email.ToString()),
                    new Claim(ClaimTypes.Name, user.Username.ToString())
                    }),
                    IssuedAt = DateTime.UtcNow,
                    Expires = DateTime.UtcNow.AddHours(expiryHours),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                user.LastLoginDate = DateTime.UtcNow;

                _context.Enumerators.Update(user);

                await _context.SaveChangesAsync();

                tokenVm = new MobileToken
                {
                    TokenString = tokenString,
                    TokenExpiryDate = (DateTime)tokenDescriptor.Expires,
                    TokenExpiryHours = expiryHours,
                    TokenIssuedDate = (DateTime)tokenDescriptor.IssuedAt,
                    User = user,
                };
                return tokenVm;
            }
            catch (Exception ex)
            {
                //do nothing
            }

            return tokenVm;
        }

        public async Task<MobileToken> AuthenticateUserAsync(string username, string password)
        {
            MobileToken tokenVm = null;

			try
			{
                var user = await _context.Enumerators.FirstOrDefaultAsync(x => x.Username == username);
                // return null if user not found
                if (user == null)
                {
                    return null;
                }


                var passwordHash = EasyMD5.Hash(password);
                if (!user.PasswordHash.Equals(passwordHash))
                {
                    return null;
                }

                // authentication successful so generate jwt token
                var tokenHandler = new JwtSecurityTokenHandler();
                var apiKey = Configuration["AppSettings:Secret"];
                int expiryHours = int.Parse(Configuration["AppSettings:TokenExpiryHours"]);
                var key = Encoding.ASCII.GetBytes(apiKey);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email.ToString()),
                    new Claim(ClaimTypes.Name, user.Username.ToString())
                    }),
                    IssuedAt = DateTime.UtcNow,
                    Expires = DateTime.UtcNow.AddHours(expiryHours),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                user.LastLoginDate = DateTime.UtcNow;

                _context.Enumerators.Update(user);

                await _context.SaveChangesAsync();

                tokenVm = new MobileToken
                {
                    TokenString = tokenString,
                    TokenExpiryDate = (DateTime)tokenDescriptor.Expires,
                    TokenExpiryHours = expiryHours,
                    TokenIssuedDate = (DateTime)tokenDescriptor.IssuedAt,
                    User = user,
                };
                return tokenVm;
            }
            catch(Exception ex)
			{
                //do nothing
			}

            return tokenVm;
        }
      
        public async Task<Token> AuthenticateASPUserAsync(string email, string password)
        {
            Token tokenVm = null;

            try
            {
                var user =  await _context.Users.FirstOrDefaultAsync(x => x.Email == email);

                if (user == null)
                {
                    return null;
                }

                //Validate Password
                var isValid = PasswordHasher.VerifyIdentityV3Hash(password, user.PasswordHash);
                if (isValid)
                {

                    // authentication successful so generate jwt token
                    var tokenHandler = new JwtSecurityTokenHandler();

                    var apiKey = Configuration["AppSettings:Secret"];
                    int expiryHours = int.Parse(Configuration["AppSettings:TokenExpiryHours"]);
                    var key = Encoding.UTF8.GetBytes(apiKey);
                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new Claim[]
                        {
                         new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                         new Claim(ClaimTypes.Email, user.Email.ToString()),
                        }),
                        IssuedAt = DateTime.UtcNow,
                        Expires = DateTime.UtcNow.AddHours(expiryHours),
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
                    };
                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    var tokenString = tokenHandler.WriteToken(token);

                    user.LoginDate = DateTime.UtcNow;

                    _context.Users.Update(user);

                    await _context.SaveChangesAsync();

                    tokenVm = new Token
                    {
                        TokenString = tokenString,
                        TokenExpiryDate = (DateTime)tokenDescriptor.Expires,
                        TokenExpiryHours = expiryHours,
                        TokenIssuedDate = (DateTime)tokenDescriptor.IssuedAt
                    };
                    return tokenVm;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                //do nothing
            }

            return tokenVm;
        }
        public LoginResultsVm Authenticatex(string username, string password)
        {
            var apiKey = Configuration["AppSettings:Secret"];
            var key = Encoding.ASCII.GetBytes(apiKey);

            var user = _context.Enumerators.SingleOrDefault(x => x.Username == username && x.IsApproved);
            if (user == null)
                return null;
            var isValid = PasswordHasher.VerifyIdentityV3Hash(password, user.PasswordHash);
            if (isValid)
            {
                var returnUser = new LoginResultsVm
                {
                    User  = user,
                    ResultStatus = true
                };

                //var psp = _context.Psps.SingleOrDefault(x => x.UserId == returnUser.Id);
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim("UserId", user.Id.ToString()),
                        new Claim("Password", password)
                    }),
                    Expires = DateTime.UtcNow.AddDays(30),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                returnUser.Token = tokenHandler.WriteToken(token);

                return returnUser;
            }
            else
            {
                return null;
            }
        }
    }

    public static class PasswordHasher
    {
        public static string GenerateIdentityV3Hash(string password, KeyDerivationPrf prf = KeyDerivationPrf.HMACSHA256, int iterationCount = 10000, int saltSize = 16)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[saltSize];
            rng.GetBytes(salt);

            var pbkdf2Hash = KeyDerivation.Pbkdf2(password, salt, prf, iterationCount, 32);
            return Convert.ToBase64String(ComposeIdentityV3Hash(salt, (uint)iterationCount, pbkdf2Hash));
        }

        private static byte[] ComposeIdentityV3Hash(byte[] salt, uint iterationCount, byte[] passwordHash)
        {
            var hash = new byte[1 + 4/*KeyDerivationPrf value*/ + 4/*Iteration count*/ + 4/*salt size*/ + salt.Length /*salt*/ + 32 /*password hash size*/];
            hash[0] = 1; //Identity V3 marker

            Buffer.BlockCopy(ConvertToNetworkOrder((uint)KeyDerivationPrf.HMACSHA256), 0, hash, 1, sizeof(uint));
            Buffer.BlockCopy(ConvertToNetworkOrder((uint)iterationCount), 0, hash, 1 + sizeof(uint), sizeof(uint));
            Buffer.BlockCopy(ConvertToNetworkOrder((uint)salt.Length), 0, hash, 1 + 2 * sizeof(uint), sizeof(uint));
            Buffer.BlockCopy(salt, 0, hash, 1 + 3 * sizeof(uint), salt.Length);
            Buffer.BlockCopy(passwordHash, 0, hash, 1 + 3 * sizeof(uint) + salt.Length, passwordHash.Length);

            return hash;
        }

        public static bool VerifyIdentityV3Hash(string password, string passwordHash)
        {
            var identityV3HashArray = Convert.FromBase64String(passwordHash);
            if (identityV3HashArray[0] != 1) throw new InvalidOperationException("passwordHash is not Identity V3");

            var prfAsArray = new byte[4];
            Buffer.BlockCopy(identityV3HashArray, 1, prfAsArray, 0, 4);
            var prf = (KeyDerivationPrf)ConvertFromNetworOrder(prfAsArray);

            var iterationCountAsArray = new byte[4];
            Buffer.BlockCopy(identityV3HashArray, 5, iterationCountAsArray, 0, 4);
            var iterationCount = (int)ConvertFromNetworOrder(iterationCountAsArray);

            var saltSizeAsArray = new byte[4];
            Buffer.BlockCopy(identityV3HashArray, 9, saltSizeAsArray, 0, 4);
            var saltSize = (int)ConvertFromNetworOrder(saltSizeAsArray);

            var salt = new byte[saltSize];
            Buffer.BlockCopy(identityV3HashArray, 13, salt, 0, saltSize);

            var savedHashedPassword = new byte[identityV3HashArray.Length - 1 - 4 - 4 - 4 - saltSize];
            Buffer.BlockCopy(identityV3HashArray, 13 + saltSize, savedHashedPassword, 0, savedHashedPassword.Length);

            var hashFromInputPassword = KeyDerivation.Pbkdf2(password, salt, prf, iterationCount, 32);

            return AreByteArraysEqual(hashFromInputPassword, savedHashedPassword);
        }

        private static bool AreByteArraysEqual(byte[] array1, byte[] array2)
        {
            if (array1.Length != array2.Length) return false;

            var areEqual = true;
            for (var i = 0; i < array1.Length; i++)
            {
                areEqual &= (array1[i] == array2[i]);
            }
            //If you stop as soon as the arrays don't match you'll be disclosing information about how different they are by the time it takes to compare them
            //this way no information is disclosed
            return areEqual;
        }

        private static byte[] ConvertToNetworkOrder(uint number)
        {
            return BitConverter.GetBytes(number).Reverse().ToArray();
        }

        private static uint ConvertFromNetworOrder(byte[] reversedUint)
        {
            return BitConverter.ToUInt32(reversedUint.Reverse().ToArray(), 0);
        }
    }
}