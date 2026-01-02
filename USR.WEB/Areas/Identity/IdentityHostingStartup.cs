[assembly: HostingStartup(typeof(USR.Web.Areas.Identity.IdentityHostingStartup))]
namespace USR.Web.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {

            });
        }
    }
}