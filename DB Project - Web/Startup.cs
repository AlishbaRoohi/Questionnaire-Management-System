using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(DB_Project___Web.Startup))]
namespace DB_Project___Web
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
