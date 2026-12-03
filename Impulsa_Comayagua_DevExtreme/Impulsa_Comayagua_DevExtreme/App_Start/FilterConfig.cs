using System.Web;
using System.Web.Mvc;

namespace Impulsa_Comayagua_DevExtreme {
    public class FilterConfig {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters) {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
