using System.Web.Http;
using Impulsa_ComayaguaP.Security;

namespace Impulsa_ComayaguaP
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // JWT: lee y valida el token en cada petición
            config.MessageHandlers.Add(new JwtAuthHandler());

            // Todo el API exige token, salvo lo marcado con [AllowAnonymous]
            config.Filters.Add(new AuthorizeAttribute());

            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
