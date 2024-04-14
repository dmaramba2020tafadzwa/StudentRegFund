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
    public class AlertController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public AlertController(UserManager<ApplicationUser> userManager, 
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            var IsRegistered = _context.Students.Any(s=>s.StudentStatus==false);
            var notifactions = _context.Alerts.Where(s => s.IsDeleted == false && s.Active == true).ToList();
            if (User.Identity.IsAuthenticated)
            {
                if (IsRegistered && user.Email != "admin@gmail.com")
                {
                    return RedirectToAction(nameof(Notification));
                }
                else
                {
                    if(user.Email == "admin@gmail.com")
                    {
                        var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                        var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                        var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                        ViewBag.RegisteredCount = registered;
                        ViewBag.NotRegisteredCount = Unregistered;
                        ViewBag.Allstudents = TotalStudent;                        
                        return View(notifactions);
                    }
                    else
                    {
                        return RedirectToAction("index" , "student");
                    }
                }                
            }
            else
            {
                return RedirectToAction("login", "Account");
            }
         
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                var getReguiredReAmount = _context.RequiredRegirationAmounts.Where(s => s.Deleted == false);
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
            }
            return View();
        }
        [HttpPost]
        public IActionResult Create(Alert alert)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = _userManager.GetUserAsync(User).Result;
            var studentId = user.StudentId;
            if (User.Identity.IsAuthenticated)
            {

                if (user.Email == "admin@gmail.com")
                {
                    var newAlerts = new Alert
                    {
                        Massage = alert.Massage,
                        Active = true,
                        DateCreated = DateTime.Now,
                        IsDeleted = false,
                        UpdatedBy = User.Identity.Name,
                        DateUpdated = DateTime.Now
                    };
                    _context.Alerts.Add(newAlerts);
                    _context.SaveChanges();
                    TempData["success"] = "Savings  added successfully";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    bool unregistered = _context.Students.Any(s => s.StudentStatus == false);
                    if(unregistered)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        return RedirectToAction("index", "Student");
                    }
                }
                
            }
            else
            {
                return RedirectToAction("login" ,"account");
            }
        }
        public async Task<IActionResult> Notification()
        {
            //var notifactionsList = _context.Alerts.Where(s => s.IsDeleted == false && s.Active == true).ToList();
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var (totalNotification, notifications) = await NotificationHelper.GetNotifications(_userManager, _context, User.Identity.Name);
            ViewBag.Notification = totalNotification;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                var getReguiredReAmount = _context.RequiredRegirationAmounts.Where(s => s.Deleted == false);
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
            }
            return View(notifications);
        }
        [AcceptVerbs("Get", "Post")]
        public IActionResult Delete( int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var alert = _context.Alerts.FirstOrDefault(s => s.Id == id);
            if (alert != null)
            {
                alert.IsDeleted = true;             
                _context.SaveChanges();
                TempData["success"] = "You have successfully Deleted";
                return RedirectToAction("Index");
            }
            return View();
        }
        public IActionResult Edit(int? Id)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (Id == null)
            {
                return NotFound();
            }
            var nofication = _context.Alerts.FirstOrDefault(c => c.Id == Id);
            if (nofication == null)
            {
                return NotFound();
            }
            return View(nofication);
        }
        [HttpPost]
        public IActionResult Edit(Alert alert)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (ModelState.IsValid)
            {
                var existingAlert = _context.Alerts.FirstOrDefault(s => s.Id == alert.Id);
                if (existingAlert != null)
                {
                    existingAlert.Massage = alert.Massage; ;
                    existingAlert.DateUpdated = DateTime.Now;
                    existingAlert.UpdatedBy = User.Identity.Name;                 
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Nofication not found.");
                }
            }
            return View(alert);
        }
    }
}
