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
    public class RequiredRegistrationAmountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public RequiredRegistrationAmountController(UserManager<ApplicationUser> userManager,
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
                        .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus==false);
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
                return View(getReguiredReAmount);
            }
            else
            {
                return RedirectToAction("login", "Student");
            }                
        }
        [HttpGet]
        public IActionResult UpdateRegAmount(int? Id)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (Id == null)
            {
                return NotFound();
            }
            var regAmount = _context.RequiredRegirationAmounts.FirstOrDefault(c => c.Id == Id);
            if (regAmount == null)
            {
                return NotFound();
            }
            return View(regAmount);
        
        }
        [HttpPost]
        public async Task<IActionResult> UpdateRegAmount(RequiredRegirationAmount requiredRegirationAmount)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (ModelState.IsValid)
            {
                var existingAmount = _context.RequiredRegirationAmounts.FirstOrDefault(s => s.Id == requiredRegirationAmount.Id);
                existingAmount.RequiredRegAmount = requiredRegirationAmount.RequiredRegAmount;
                existingAmount.UpdatedBy = User.Identity.Name;
                existingAmount.DateUpdated = DateTime.Now;
              //  _context.RequiredRegirationAmounts.Update(requiredRegirationAmount);
                await _context.SaveChangesAsync();
                TempData["success"] = "Reg amount  updated saccessfully";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
    }
}
