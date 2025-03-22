using Microsoft.AspNetCore.Mvc;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using System.Diagnostics;

namespace NIA_4_CRM.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CrmContext _context;

        public HomeController(ILogger<HomeController> logger, CrmContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.MemberCount = _context.Members.Count(m => !m.IsArchived);

            ViewBag.OpportunitiesCount = _context.Opportunities.Count(o => !o.IsArchived);

            ViewBag.CancellationsCount = _context.Members.Count(m => m.IsArchived);

            //var opportunities = _context.Opportunities.ToList();
            //ViewBag.OpportunitiesCount = opportunities.Count;

            //var activeBusinesses = _context.Members.ToList();
            //ViewBag.BusinessCount = activeBusinesses.Count;

            //var cancellations = _context.CancelledMembers.ToList();
            //ViewBag.CancellationsCount = cancellations.Count;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}

