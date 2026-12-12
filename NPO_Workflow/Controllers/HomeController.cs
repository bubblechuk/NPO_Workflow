using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPO_Workflow.ViewModels;
using System.Diagnostics;
using NPO_Workflow.DAL;

namespace NPO_Workflow.Controllers
{

    [Authorize]
    public class HomeController : Controller
    {
        public IActionResult Index([FromServices] NPOContext context)
        {

            var query = context.Technologies.Count(te =>
                !te.IsDeleted && (te.BeginDate == null || te.EndDate == null));
            ViewBag.Count = query;
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            ViewBag.StatusCode = statusCode;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
