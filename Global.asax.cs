using System.Web;
using System.Web.Http;
using AdoNetDataService.App_Start;

namespace AdoNetDataService
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
