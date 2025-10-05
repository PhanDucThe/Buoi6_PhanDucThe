using System.Web;
using System.Web.Mvc;

namespace PhanDucThe_200123915
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
