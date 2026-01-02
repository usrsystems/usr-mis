namespace USR.Api.Services
{
	public class EnumeratorServices
	{
		private readonly ApplicationDbContext _context;
		public EnumeratorServices(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<Enumerator> GetAuthencticatedUserAsync(ClaimsPrincipal claimsPrincipal)
		{
			var currentUser = claimsPrincipal;

			Enumerator user; 

			try
			{
				var userId = currentUser.Claims.Where(u => u.Type == ClaimTypes.NameIdentifier).SingleOrDefault().Value;

				if (!string.IsNullOrEmpty(userId))
				{
					 user = await _context.Enumerators.FindAsync(int.Parse(userId));
					if(user != null)
					{
						return user;
					}
					//user = _context.Enumerators.SingleOrDefault(en => en.NationalIdNo == "111222");
				}
			}
			catch(Exception ex)
			{
				return null;
			}
			return null;
		}
	}
}
