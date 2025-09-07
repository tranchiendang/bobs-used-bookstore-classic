using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Bookstore.Web.Areas
{
    public static class AdminAreaRegistration
    {
        public static string AreaName => "Admin";

        public static void RegisterAdminArea(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapAreaControllerRoute(
                name: "Admin_default",
                areaName: AreaName,
                pattern: "Admin/{controller=Home}/{action=Index}/{id?}",
                constraints: null,
                dataTokens: new { area = AreaName, namespaces = new[] { "Bookstore.Web.Areas.Admin.Controllers" } }
            );
        }
    }
}
