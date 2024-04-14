using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentRegFund.Data;
using StudentRegFund.Helper;
using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public HomeController(ILogger<HomeController> logger, UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public async Task< IActionResult> Index()
        {
            //var stu = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").ToList();
            var user = await _userManager.GetUserAsync(User);
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);

            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
			{
                if (user.Email == "admin@gmail.com")
				{
                    var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                    var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                    var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                    ViewBag.RegisteredCount = registered;
                    ViewBag.NotRegisteredCount = Unregistered;
                    ViewBag.Allstudents = TotalStudent;
                }
				else
				{
                    return RedirectToAction("Index", "Student");              
               }
            }          
           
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
