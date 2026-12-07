using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Impulsa_ComayaguaP.Security
{
    public class JwtAuthHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var auth = request.Headers.Authorization;

            if (auth != null
                && auth.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(auth.Parameter))
            {
                try
                {
                    var principal = JwtHelper.ValidarToken(auth.Parameter);
                    Thread.CurrentPrincipal = principal;
                    if (HttpContext.Current != null)
                    {
                        HttpContext.Current.User = principal;
                    }
                }
                catch (Exception)
                {
                    // Token inválido o vencido: sigue como anónimo y [Authorize] responde 401.
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
