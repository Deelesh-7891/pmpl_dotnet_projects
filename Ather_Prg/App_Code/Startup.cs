using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Ratan_Prg.Startup))]
namespace Ratan_Prg
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
