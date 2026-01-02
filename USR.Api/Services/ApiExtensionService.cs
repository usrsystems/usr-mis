namespace USR.Api.Services
{
    public class ApiExtensionService
    {
        private readonly ApplicationDbContext _context;

        public ApiExtensionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SystemCodeDetail> GetSystemCodeDetailAsync(string systemCode, string code)
        {
            var systemcode = await _context.SystemCodeDetails
                .Include(c => c.SystemCode)
                .FirstOrDefaultAsync(c => c.SystemCode.Code == systemCode && c.Code == code);

            return systemcode;
        }
    }
}

