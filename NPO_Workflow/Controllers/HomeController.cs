using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPO_Workflow.ViewModels;
using System.Diagnostics;
using NPO_Workflow.DAL;

namespace NPO_Workflow.Controllers
{

    [AllowAnonymous]
    public class HomeController : Controller
    {
        public IActionResult Index([FromServices] NPOContext context)
        {

            return View();
        }

        public IActionResult Error(int? statusCode = null)
        {
            ViewBag.StatusCode = statusCode;
            return View();
        }
    }
}
