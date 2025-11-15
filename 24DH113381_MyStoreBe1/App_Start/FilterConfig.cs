using System.Web;
using System.Web.Mvc;

namespace _24DH113381_MyStoreBe1
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
