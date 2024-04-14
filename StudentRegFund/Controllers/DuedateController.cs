using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentRegFund.Data;
using StudentRegFund.Helper;
using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    public class DuedateController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public DuedateController(UserManager<ApplicationUser> userManager,
           SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var data = _context.Duedates.Where(s => s.IsDeleted == false).ToList();
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (user.Email == "admin@gmail.com")
            {
                ViewBag.RegisteredCount = _context.Students
                  .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                  .Count();
                ViewBag.NotRegisteredCount = _context.Students
                    .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                    .Count();
                ViewBag.Allstudents = _context.Students
                    .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                    .Count();
            }
            else
            {
                var isRegistered = _context.Students
                    .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                if (isRegistered)
                {
                    ViewBag.NotRegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                    ViewBag.RegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                }
                else
                {
                    ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                    ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are  registered.</span>";
                }
                ViewBag.Allstudents = 1;
            }
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var data = _context.Duedates.Where(s => s.IsDeleted == false).ToList();
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (user.Email == "admin@gmail.com")
            {
                ViewBag.RegisteredCount = _context.Students
                  .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                  .Count();
                ViewBag.NotRegisteredCount = _context.Students
                    .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                    .Count();
                ViewBag.Allstudents = _context.Students
                    .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                    .Count();
            }
            else
            {
                var isRegistered = _context.Students
                    .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                if (isRegistered)
                {
                    ViewBag.NotRegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                    ViewBag.RegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                }
                else
                {
                    ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                    ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are  registered.</span>";
                }
                ViewBag.Allstudents = 1;
            }
            return View();
        }
        [HttpPost]
        public IActionResult Create(Duedate duedate)
        {
            if(ModelState.IsValid)
            {                
                _context.Duedates.Add(duedate);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(duedate);
        }
        [HttpGet]
        public async  Task<IActionResult> Edit(int? Id)
        {
            var data = _context.Duedates.Where(s => s.IsDeleted == false).ToList();
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (Id == null)
            {
                return NotFound();
            }
            var duedates = _context.Duedates.FirstOrDefault(c => c.Id == Id);
            if (duedates == null)
            {
                return NotFound();
            }
          
            var user = await _userManager.GetUserAsync(User);
            if (user.Email == "admin@gmail.com")
            {
                ViewBag.RegisteredCount = _context.Students
                  .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                  .Count();
                ViewBag.NotRegisteredCount = _context.Students
                    .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                    .Count();
                ViewBag.Allstudents = _context.Students
                    .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                    .Count();
            }
            else
            {
                var isRegistered = _context.Students
                    .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                if (isRegistered)
                {
                    ViewBag.NotRegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                    ViewBag.RegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                }
                else
                {
                    ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                    ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are  registered.</span>";
                }
                ViewBag.Allstudents = 1;
            }
            return View(duedates);
        }
        [HttpPost]
         public IActionResult Edit(Duedate duedate)
        {
            if (ModelState.IsValid)
            {
                var existingDate = _context.Duedates.FirstOrDefault(s => s.Id == duedate.Id);
                if (existingDate != null)
                {
                    existingDate.SetDueDate = duedate.SetDueDate;
                    existingDate.DateUpdated = DateTime.Now;
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Duedate not found.");
                }
            }
            return View(duedate);
        }       
    }
}
