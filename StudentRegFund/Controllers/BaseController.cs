using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentRegFund.Data;
using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    public class BaseController : Controller
    {
        protected readonly OnlineApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
      
        public BaseController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        protected async Task SetStudentCounts(string userEmail)
        {
            var user = await _userManager.GetUserAsync(User);
            if (userEmail == "admin@gmail.com")
            {
                ViewBag.RegisteredCount = _context.Students
                    .Where(x => !x.Deleted && x.Active && x.Email != "admin@gmail.com" && x.StudentStatus)
                     .Count();
                ViewBag.NotRegisteredCount = _context.Students
                    .Where(x => !x.Deleted && x.Active && x.Email != "admin@gmail.com" && !x.StudentStatus)
                    .Count();
                ViewBag.Allstudents = _context.Students
                    .Where(x => !x.Deleted && x.Active && x.Email != "admin@gmail.com")
                    .Count();
            }
            else
            {
                var isRegistered = _context.Students
                    .Any(x => !x.Deleted && x.Id == user.StudentId && !x.StudentStatus);

                if (isRegistered)
                {
                    ViewBag.NotRegisteredCount = "<span style='color:red; font-size:17px;'>You are not registered.</span>";
                    ViewBag.RegisteredCount = "<span style='color:red; font-size:17px;'>You are not registered.</span>";
                }
                else
                {
                    ViewBag.NotRegisteredCount = "<span style='color:green; font-size:17px;'>You're registered.</span>";
                    ViewBag.RegisteredCount = "<span style='color:green; font-size:17px;'>You are  registered.</span>";
                }
                ViewBag.Allstudents = 1;
            }
        }
    }
}
